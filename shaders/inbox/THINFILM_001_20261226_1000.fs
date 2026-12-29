/*{
  "DESCRIPTION": "THINFILM_001 - Full-bleed iridescent soap-bubble thin-film interference v3 with spectral prism contours (no center gap, no edgeMask)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["THINFILM", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.4, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.96, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.78, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.28, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p.x += 0.52 / fi * sin(fi * p.y + t * 0.85 + fi);
    p.y += 0.52 / fi * cos(fi * p.x - t * 0.72 + fi * 0.8);
  }

  float thickness = 2.8 + 1.4 * sin(p.x * 1.4 + p.y * 1.2 - t * 1.1) + 0.65 * cos(length(p) * 1.8);
  vec3 irid = 0.5 + 0.5 * cos(thickness * 3.14159 + vec3(0.0, 2.094, 4.188));
  float ridge = exp(-abs(sin(thickness * 3.8)) * 10.0);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, irid.r);
  col = mix(col, uColorC.rgb, irid.g * 0.45);
  col *= (0.32 + 1.15 * ridge) * (0.85 + 0.45 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
