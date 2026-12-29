/*{
  "DESCRIPTION": "FILAMENT_001 - Full-bleed glowing plasma filament web v3 with zero floor stepping and silk-thin harmonic arcs",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["FILAMENT", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uTension", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.88, 0.18, 1.0, 1.0] },
    { "NAME": "uColorSpark", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.34, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.32 * uAudioLow;

  // 8 silky intersecting electric filaments sweeping full 16:9 canvas
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float ang = fi * 0.392699 + sin(t * 0.25 + fi * 0.7) * 0.35;
    float ca = cos(ang), sa = sin(ang);
    vec2 rp = vec2(ca * uv.x - sa * uv.y, sa * uv.x + ca * uv.y);

    float wave = sin(rp.x * (2.6 + fi * 0.32) * uTension + t * (1.2 + 0.18 * fi) + fi * 1.3) * 0.18 * beat;
    float d = abs(rp.y - wave);
    float core = exp(-d * 48.0);
    float halo = exp(-d * 9.5) * 0.28;

    float travel = 0.55 + 0.45 * sin(rp.x * 4.5 - t * 3.8 + fi * 2.1);
    vec3 fCol = mix(uColorA.rgb, uColorB.rgb, fi / 7.0);
    col += fCol * (core * 0.95 + halo) * travel;

    float spark = pow(max(0.0, sin(rp.x * 3.2 - t * 4.2 + fi * 1.7)), 10.0) * core;
    col += mix(uColorSpark.rgb, vec3(1.0), 0.55) * spark * (0.65 + 0.8 * uAudioHigh);
  }

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
