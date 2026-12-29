/*{
  "DESCRIPTION": "PHOTOELAS_001 - Full-bleed rainbow photoelastic stress-field interference fringes v3 around dynamic stress poles (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PHOTOELAS", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.00, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFringes", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.94, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.98, 0.22, 0.78, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.26, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p1 = vec2(sin(t * 0.48) * 0.42, cos(t * 0.37) * 0.26);
  vec2 p2 = vec2(cos(t * 0.53) * 0.46, sin(t * 0.42) * 0.28);
  vec2 p3 = vec2(sin(t * 0.31 + 2.1) * 0.32, sin(t * 0.61) * 0.34);

  float d1 = max(length(uv - p1), 0.03);
  float d2 = max(length(uv - p2), 0.03);
  float d3 = max(length(uv - p3), 0.03);

  float stress = 0.55 / d1 + 0.55 / d2 - 0.42 / d3;
  float phase = stress * (uFringes * 0.55) - t * 2.2;

  // Spectral birefringence fringe bands
  vec3 spec = 0.5 + 0.5 * cos(phase + vec3(0.0, 2.094, 4.188));
  float sharp = pow(0.5 + 0.5 * cos(phase * 2.0), 3.0);
  vec3 baseCol = mix(uColorA.rgb, uColorB.rgb, spec.r);
  baseCol = mix(baseCol, uColorC.rgb, spec.g * 0.55);

  float poleGlow = (exp(-d1 * 8.0) + exp(-d2 * 8.0) + exp(-d3 * 9.0)) * 0.55;
  vec3 col = baseCol * (0.28 + 1.05 * sharp) + vec3(1.0, 0.94, 0.80) * poleGlow * (0.7 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
