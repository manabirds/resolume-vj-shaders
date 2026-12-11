/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "gateRepeatSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "bloomThick", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "colorSwap", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanGlow", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "magentaGlow", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.x) * 0.866025 + p.y * 0.5, p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

  vec3 col = vec3(0.0);

  // 1. High-Speed 3D Perspective Hexagon Gates traveling forward
  for(float i = 0.0; i < 4.0; i += 1.0) {
    float zOffset = fract(tLoop * gateRepeatSpeed + i * 0.25);
    float zDist = mix(2.5, 0.15, zOffset);
    vec2 pGate = uv * zDist;
    float h = hexDist(pGate);
    float gateRing = abs(h - 0.85) - 0.015;
    float gateGlow = (0.008 / (abs(gateRing) + 0.008)) * (1.0 - zOffset * 0.7);
    col += cyanGlow.rgb * gateGlow * (0.8 + beat * 0.5);
  }

  // 2. Concert V-shaped Laser Fans & Moving Spotlights
  vec2 laserUV = uv;
  laserUV.x = abs(laserUV.x); // Mirror symmetry

  for(int j = 0; j < 4; j++) {
    float fanIdx = float(j);
    float laserAngle = 0.35 + fanIdx * 0.28 * laserSpread + sin(tCycle + fanIdx * 1.5) * 0.15;
    vec2 beamDir = vec2(sin(laserAngle), cos(laserAngle));
    float beam = abs(dot(laserUV - vec2(0.0, -0.6), vec2(beamDir.y, -beamDir.x)));
    float intensity = exp(-beam * 55.0 / bloomThick) * smoothstep(-0.6, 1.0, laserUV.y);
    col += magentaGlow.rgb * intensity * (0.6 + beat * 0.8);
  }

  // 3. Central Convergence Target Spark
  float centerPulse = exp(-length(uv) * 15.0) * (0.8 + beat * 1.2);
  col += vec3(1.0) * centerPulse;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
