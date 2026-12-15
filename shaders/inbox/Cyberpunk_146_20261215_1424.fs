/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "laserCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "depthRepeat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(in vec2 p, in float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float loopZ = fract(TIME * speed);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  vec3 col = vec3(0.0);
  
  // Mirror symmetric X-fan concert lasers
  vec2 lUV = vec2(abs(uv.x), uv.y);
  float numLasers = floor(laserCount);
  for (int i = 0; i < 16; i++) {
    if (float(i) >= numLasers) break;
    float fi = float(i);
    float angle = 0.2 + fi * (1.1 / numLasers) + sin(t + fi * 0.4) * 0.12;
    vec2 lDir = vec2(cos(angle), sin(angle));
    float dist = abs(dot(lUV - vec2(0.0, -0.6), vec2(-lDir.y, lDir.x)));
    vec3 lCol = hsv2rgb(vec3(fract(hueShift + fi * 0.08), 0.9, 1.0));
    col += lCol * (laserWidth / (dist + 0.003)) * laserGlow * (0.6 + 0.4 * beat);
  }
  
  // Approaching Hexagonal Neon Gates
  for (int k = 0; k < 6; k++) {
    float z = float(k) - loopZ * depthRepeat;
    if (z > 0.0) {
      float scale = 1.0 / (z * 0.6 + 0.3);
      vec2 pGate = uv * scale;
      float dHex = abs(sdHexagon(pGate, 0.75));
      float gateGlow = (0.015 / (dHex + 0.005)) * laserGlow;
      vec3 gCol = hsv2rgb(vec3(fract(hueShift + 0.5 + float(k) * 0.1), 0.85, 1.0));
      col += gCol * gateGlow * smoothstep(6.0, 1.0, z);
    }
  }
  
  // Laser overlay additive max alpha
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
