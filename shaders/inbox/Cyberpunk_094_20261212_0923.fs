/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "neonThickness", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserAngle", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  vec3 col = vec3(0.0);
  const int GATES = 8;
  float repeatSpacing = 1.0 / float(GATES);

  for (int i = 0; i < GATES; i++) {
    float progress = fract(float(i) * repeatSpacing - cycle * tunnelDensity);
    float z = mix(4.0, 0.15, progress);
    float pScale = 1.0 / z;
    vec2 p = uv * z;

    float d = abs(sdHexagon(p, 0.65)) - neonThickness * z;
    float beam = (0.012 / (abs(d) + 0.012)) * glowIntensity;

    float gateHue = fract(0.5 + float(i) * 0.12 + hueShift);
    vec3 gateCol = hsv2rgb(vec3(gateHue, 0.9, 1.0));
    col += gateCol * beam * smoothstep(4.0, 2.5, z) * (0.8 + beat * 0.5);
  }

  vec2 fanUV = abs(uv);
  float laserD = abs(fanUV.y - fanUV.x * laserAngle) - 0.006;
  float laserGlow = (0.008 / (abs(laserD) + 0.008)) * (1.0 + beat * 0.8 + audioBass * 0.5);
  vec3 laserCol = hsv2rgb(vec3(fract(0.95 + hueShift), 0.95, 1.0));
  col += laserCol * laserGlow * glowIntensity;

  col = col / (1.0 + col * 0.25);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
