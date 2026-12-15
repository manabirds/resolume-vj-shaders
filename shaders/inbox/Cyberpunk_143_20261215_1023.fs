/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

float hexSDF(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed * 0.125, 1.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulse + audioBass * 0.4;
  
  vec3 col = vec3(0.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= gateCount) break;
    float z = fract(i / gateCount - loopTime);
    float scale = 0.05 + 1.8 * z * z;
    float rot = z * twist * 3.14159265 + sin(loopTime * 6.2831853) * 0.3;
    float c = cos(rot); float s = sin(rot);
    vec2 pRot = mat2(c, -s, s, c) * uv / scale;

    float d = abs(hexSDF(pRot, 0.75)) * scale;
    float edge = 0.003 / (d + 0.002);
    
    float gateHue = fract(hueShift + z * 0.4 + 0.55);
    vec3 gateColor = hsv(gateHue, 0.9, 1.0);
    col += gateColor * edge * z * laserGlow;
  }

  // X-wing lasers radiating from center
  for (int j = 0; j < 4; j++) {
    float laserAngle = float(j) * 1.5707963 + 0.785398 + sin(loopTime * 6.2831853) * 0.2;
    vec2 dir = vec2(cos(laserAngle), sin(laserAngle));
    float laserDist = abs(dot(uv, vec2(-dir.y, dir.x)));
    float beam = 0.004 / (laserDist + 0.015) * smoothstep(0.05, 0.7, r);
    vec3 lCol = hsv(fract(hueShift + float(j) * 0.25), 0.95, 1.0);
    col += lCol * beam * laserGlow * (0.8 + beatPulse * 0.6);
  }

  // Center glow portal
  col += hsv(hueShift + 0.8, 0.7, 1.0) * (0.015 / (r + 0.03)) * (1.0 + beatPulse);
  col = col / (1.0 + col * 0.7);

  gl_FragColor = vec4(col, 1.0);
}
