/*{
  "DESCRIPTION": "HOPFRING_001 - Full-bleed linked Hopf fibration neon ring portal v3 with counter-orbiting energy halos (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HOPFRING", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.84, 0.16, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  int count = 12;
  float beat = 1.0 + 0.16 * uAudioLow;

  // Linked orbiting Hopf-projected circle family
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float theta = fi * (6.2831853 / float(count)) + t * 0.38;
    float orbitR = (0.28 + 0.08 * sin(t * 0.65 + fi * 0.5)) * beat;
    vec2 center = vec2(cos(theta), sin(theta)) * orbitR;
    float ringR = 0.34 + 0.05 * cos(t * 0.9 - fi * 0.8);
    float d = abs(length(uv - center) - ringR);
    float core = exp(-d * 46.0);
    float halo = exp(-d * 10.5) * 0.28;
    float pulse = 0.55 + 0.45 * sin(theta * 2.0 - t * 2.6);
    vec3 rCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(theta + t * 0.7));
    col += rCol * (core * 0.92 + halo) * pulse;
  }

  float innerCore = exp(-length(uv) * 5.8) * (0.75 + 0.55 * uAudioHigh);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * innerCore * 0.85;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
