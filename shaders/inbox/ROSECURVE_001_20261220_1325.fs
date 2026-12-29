/*{
  "DESCRIPTION": "ROSECURVE_001 - Full-bleed blooming polar rose curve mandala v3 with layered neon harmonic petals",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ROSECURVE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.72, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.16 * uAudioLow;

  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float roseR = abs(cos((uPetals + fi) * 0.5 * (ang + t * 0.28 * dir))) * (0.28 + 0.14 * fi) * beat;
    float d = abs(r - roseR);
    float core = exp(-d * 44.0);
    float halo = exp(-d * 9.5) * 0.34;
    vec3 pCol = mix(uColorA.rgb, uColorB.rgb, fi / 4.0);
    col += pCol * (core * 1.15 + halo);
  }

  float coreGlow = exp(-r * 6.8) * (0.85 + 0.55 * uAudioHigh);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * coreGlow;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
