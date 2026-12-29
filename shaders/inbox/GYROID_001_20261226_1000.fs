/*{
  "DESCRIPTION": "GYROID_001_20261226_1000 - Full-bleed bioluminescent 3D gyroid lattice contour v3 with volumetric wave drift and dual-band exponential glow",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GYROID", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.2, "MIN": 2.5, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 0.88, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.64, 0.16, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.46, 0.18, 1.0] }
  ]
}*/

float gyroidField(vec3 p) {
  return dot(sin(p), cos(p.yzx));
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dual-depth glowing 3D gyroid minimal surface slices (smooth continuous motion, ultra-fast)
  float ang = t * 0.18;
  float ca = cos(ang), sa = sin(ang);
  vec2 rUv = mat2(ca, -sa, sa, ca) * uv;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float depthScale = uScale * (1.0 + fi * 0.52);
    float zSlice = t * (0.72 + fi * 0.28) + fi * 2.1;
    vec3 p = vec3(rUv * depthScale + vec2(sin(t * 0.4 + fi), cos(t * 0.35 + fi * 1.4)) * 0.85, zSlice);

    float g = gyroidField(p);
    // Primary neon contour membrane + secondary inner ripple contour
    float ridge = abs(g);
    float iso2 = abs(abs(g) - (0.48 + 0.12 * sin(t * 1.4 + fi)));

    float core = exp(-ridge * 22.0);
    float halo = exp(-ridge * 5.2) * 0.45;
    float fine = exp(-iso2 * 30.0) * 0.55;

    float layerWeight = (1.0 - fi * 0.26);
    float cMix = 0.5 + 0.5 * sin(g * 2.6 + fi * 1.8 - t * 0.9);
    vec3 lCol = mix(uColorA.rgb, uColorB.rgb, cMix);
    if (i == 2) {
      lCol = mix(uColorC.rgb, uColorA.rgb, 0.5 + 0.5 * sin(zSlice * 0.8));
    }

    float pulse = 0.55 + 0.45 * sin(length(uv) * 5.5 - t * 2.4 + fi * 1.5);
    col += lCol * (core * 1.15 + halo + fine * (0.75 + 0.55 * uAudioHigh)) * layerWeight * pulse;
  }

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.24);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
