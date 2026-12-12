/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-energy EDM Festival Neon Hexagon Tunnel & Laser Fans with deep perspective.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserFanCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), p.x * 0.8660254 + p.y * 0.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassImpulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.5 + 0.1);
  float r = length(uv);
  float phi = atan(uv.y, uv.x);

  vec3 col = vec3(0.005, 0.008, 0.02);

  // Symmetrical volumetric laser fan
  float fanAngle = abs(mod(phi * laserFanCount * 0.5 + 3.14159, 3.14159) - 1.57079);
  float laserBeam = 0.003 / (abs(fanAngle) + 0.015);
  vec3 laserCol = mix(neonColorA.rgb, neonColorB.rgb, 0.5 + 0.5 * sin(phi * 2.0 + hueShift * 6.28));
  col += laserCol * laserBeam * (1.0 - smoothstep(0.0, 1.3, r)) * (0.8 + audioHigh * 0.8);

  // Hexagonal tunnel gates rushing toward screen
  float loopPeriod = 8.0;
  float loopProgress = mod(TIME * speed, loopPeriod) / loopPeriod;
  float zSpeed = loopProgress * 6.0;

  for (int i = 0; i < 9; i++) {
    float fi = float(i);
    float z = mod(fi * 0.7 - zSpeed, 6.3) + 0.08;
    float pScale = 1.0 / (z * 0.7 + 0.15);
    vec2 pScreen = uv * pScale;

    float hD = abs(hexDist(pScreen) - (1.1 + bassImpulse * 0.25));
    float gateBeam = 0.018 / (hD * 22.0 + 0.04);

    float gateBlend = 0.5 + 0.5 * sin(fi * 0.9 + hueShift * 6.283);
    vec3 gCol = mix(neonColorA.rgb, neonColorB.rgb, gateBlend);
    float depthFog = exp(-z * 0.42);
    col += gCol * gateBeam * depthFog * glowIntensity;
  }

  // Central high-energy horizon glare
  col += neonColorA.rgb * (0.015 / (r + 0.04)) * (0.6 + bassImpulse);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
