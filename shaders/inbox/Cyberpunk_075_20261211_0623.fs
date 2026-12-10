/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulse * 0.35 + audioBass * 0.4;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float zOff = loopProgress;

  vec3 col = vec3(0.01, 0.01, 0.02);
  vec2 p = uv;
  p.x = abs(p.x);

  // Neon Hexagon Gates rushing forward
  for (int i = 1; i <= 10; i++) {
    float fi = float(i);
    float z = fract(fi / 10.0 - zOff);
    float depth = max(z, 0.02);
    vec2 gateUV = uv / (depth * 1.8 + 0.1);
    float angle = atan(gateUV.y, gateUV.x) + 3.14159265 / 6.0;
    float r = length(gateUV);
    float hexDist = r * cos(mod(angle, 3.14159265 / 3.0) - 3.14159265 / 6.0);
    float edge = abs(hexDist - (1.1 + beatPulse * 0.2));
    float beam = (0.012 / (edge + 0.008)) * (1.0 - depth);
    vec3 gateCol = mix(primaryColor.rgb, secondaryColor.rgb, fract(fi * 0.2 + zOff));
    col += gateCol * beam * glowIntensity * 0.4;
  }

  // Mirror-Symmetric Laser Fan Beams
  float laserAngle = atan(p.y + 0.35, p.x);
  float laserFan = sin(laserAngle * gateDensity * 0.5 + loopProgress * 6.2831853);
  laserFan = pow(clamp(laserFan * 0.5 + 0.5, 0.0, 1.0), 16.0);
  float beamDist = length(vec2(p.x, p.y + 0.35));
  float fanMask = exp(-beamDist * 1.5) * laserFan;
  col += secondaryColor.rgb * fanMask * (1.2 + beatPulse) * glowIntensity;

  // Perspective Neon Floor Grid
  if (uv.y < -0.05) {
    float pZ = -0.35 / (uv.y - 0.02);
    float pX = uv.x * pZ * laserSpread;
    float gridLines = smoothstep(0.08, 0.0, abs(fract(pX) - 0.5)) + smoothstep(0.08, 0.0, abs(fract(pZ - loopProgress * 8.0) - 0.5));
    float floorFog = exp(-pZ * 0.25);
    col += primaryColor.rgb * gridLines * floorFog * 0.45 * glowIntensity;
  }

  // Central High-Energy Flare
  float centerGlow = 0.018 / (length(uv) + 0.035);
  col += mix(primaryColor.rgb, vec3(1.0), 0.6) * centerGlow * (0.8 + beatPulse);

  if (hueShift > 0.001) {
    vec3 hsv = rgb2hsv(col);
    hsv.x = fract(hsv.x + hueShift);
    col = hsv2rgb(hsv);
  }
  col = col / (1.0 + col * 0.6);
  gl_FragColor = vec4(col, 1.0);
}
