/*{
  "DESCRIPTION": "Abstract_001 - Full-bleed kinetic harmonic wave ribbons v3 with neon symmetry interference and festival bloom",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Abstract", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.72, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.35 * uAudioLow;

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float freq = 1.8 + fi * 0.55;
    float amp = (0.14 + 0.045 * sin(t * 0.9 + fi)) * beat;
    float yCurve = amp * sin(uv.x * freq * (uWaves * 0.25) + t * (1.2 + fi * 0.25) + fi * 1.1)
                 + amp * 0.45 * cos(uv.x * (freq * 1.7) - t * 1.6);
    float d = abs(uv.y - yCurve);
    float dMir = abs(uv.y + yCurve);
    float core = exp(-d * 32.0) + exp(-dMir * 32.0);
    float halo = (exp(-d * 6.5) + exp(-dMir * 6.5)) * 0.35;

    float cMix = fi / 5.0;
    vec3 ribCol = mix(uColorA.rgb, uColorB.rgb, cMix);
    if (i == 2 || i == 5) {
      ribCol = mix(ribCol, uColorC.rgb, 0.45 + 0.35 * uAudioHigh);
    }
    col += ribCol * (core * 0.85 + halo * 0.65);
  }

  // Cross-diagonal subtle laser harmonic weave
  float diag = abs(sin((uv.x * 3.0 + uv.y * 2.2) + t * 0.9) * cos((uv.x * 2.2 - uv.y * 3.0) - t * 0.7));
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * exp(-diag * 10.0) * 0.28;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
