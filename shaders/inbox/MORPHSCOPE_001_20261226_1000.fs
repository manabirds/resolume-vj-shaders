/*{
  "DESCRIPTION": "MORPHSCOPE_001 - Full-bleed morphing neon kaleidoscope mirror v3 with dynamic petal folds and glowing prisms (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MORPHSCOPE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFolds", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.18, 0.82, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x) + t * 0.22;
  float seg = 6.2831853 / max(uFolds, 3.0);
  ang = abs(mod(ang + seg * 0.5, seg) - seg * 0.5);

  vec2 p = vec2(cos(ang), sin(ang)) * r;
  p += vec2(sin(t * 0.45) * 0.18, cos(t * 0.38) * 0.14);

  // Morphing sacred geometric fold ribs
  float d1 = abs(sin(p.x * 9.0 + cos(p.y * 7.0 - t * 1.4) + t * 1.1));
  float d2 = abs(cos(length(p) * 11.0 - t * 2.2) - 0.35 * sin(ang * uFolds * 0.5));
  float rib1 = exp(-d1 * 18.0);
  float rib2 = exp(-d2 * 22.0);
  float halo = exp(-d1 * 4.8) * 0.36 + exp(-d2 * 6.0) * 0.32;
  float core = exp(-r * 6.5) * (0.75 + 0.55 * uAudioLow);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(r * 4.5 - t * 1.3 + ang * 2.0)) * (rib1 + halo);
  col += mix(uColorB.rgb, uColorA.rgb, 0.5 + 0.5 * cos(r * 5.0 + t * 0.9)) * rib2 * 0.95;
  col += mix(uColorGold.rgb, vec3(1.0), 0.48) * (core + rib1 * rib2 * 1.2) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
