/*{
  "DESCRIPTION": "RIPPLECELL_001 - Full-bleed concentric water-drop interference ripple cells v3 with iridescent caustic rings (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["RIPPLECELL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.36, 0.32, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.32, 0.78, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float field = 0.0;
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    vec2 center = vec2(
      sin(t * (0.42 + 0.08 * fi) + fi * 1.9) * 0.58,
      cos(t * (0.37 + 0.09 * fi) - fi * 1.4) * 0.38
    );
    float d = length(uv - center);
    field += sin(d * uFreq - t * (3.2 + 0.35 * fi)) * exp(-d * 0.52);
  }

  float normF = field * 0.35;
  float crest = exp(-abs(fract(normF * 2.5) - 0.5) * 18.0);
  float halo = exp(-abs(normF) * 4.2) * 0.48;
  float node = pow(max(0.0, field * 0.25), 3.0) * (0.75 + 0.65 * uAudioHigh);

  vec3 rippleCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(field * 1.8 + t * 0.8));
  rippleCol = mix(rippleCol, uColorC.rgb, smoothstep(0.3, 0.9, abs(normF)));

  vec3 col = rippleCol * (crest * 1.15 + halo);
  col += vec3(1.0, 0.95, 0.82) * node * 0.85;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
