/*{
  "DESCRIPTION": "SILKMARBLE_001 - Full-bleed iridescent liquid silk marble ribbons v3 with domain-warped contour sheen",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SILKMARBLE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.8, "MIN": 1.2, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.92, 0.96, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.22, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.36, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  // Iterative domain warp for silky fluid marble folds
  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    p.x += 0.58 / fi * sin(fi * p.y + t * 0.85 + 0.5 * fi);
    p.y += 0.58 / fi * cos(fi * p.x - t * 0.72 + 0.3 * fi);
  }

  float band = 0.5 + 0.5 * sin(p.x * 1.45 + p.y * 1.15);
  float ridgeA = exp(-abs(sin(p.x * 1.9 + p.y * 0.9)) * 7.5);
  float ridgeB = exp(-abs(cos(p.x * 1.1 - p.y * 2.1 + t * 0.6)) * 9.0);
  float vein = pow(max(0.0, ridgeA * 0.7 + ridgeB * 0.55), 1.6);

  vec3 silkCol = mix(uColorA.rgb, uColorB.rgb, band);
  vec3 col = silkCol * (0.28 + 1.05 * ridgeA + 0.72 * ridgeB);
  col += mix(uColorGold.rgb, vec3(1.0), 0.42) * vein * (0.65 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
