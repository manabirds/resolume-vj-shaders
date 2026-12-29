/*{
  "DESCRIPTION": "DIAMOND_001 - Full-bleed faceted diamond bevel grid v3 with sweeping prism light bursts (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DIAMOND", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.10, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.5, "MAX": 11.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.78, 1.0] },
    { "NAME": "uColorSpark", "TYPE": "color", "DEFAULT": [1.0, 0.90, 0.42, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * uScale + vec2(t * 0.24, -t * 0.16);
  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;

  // Diamond Manhattan bevel metric
  float dm = abs(f.x) + abs(f.y);
  float outerRim = exp(-abs(dm - 0.48) * 34.0);
  float innerRim = exp(-abs(dm - 0.28) * 32.0) * 0.85;
  float halo = exp(-abs(dm - 0.48) * 8.0) * 0.38;

  // Cross-diagonal facet crease lines
  float crossL = exp(-min(abs(f.x), abs(f.y)) * 36.0) * (1.0 - smoothstep(0.28, 0.48, dm)) * 0.55;

  float chase = 0.38 + 0.62 * pow(0.5 + 0.5 * sin(length(id) * 0.9 - t * 3.4), 3.0);
  float glint = pow(max(0.0, sin((id.x - id.y) * 1.4 - t * 4.2)), 6.0) * (0.65 + 0.75 * uAudioHigh);
  float fill = (1.0 - smoothstep(0.05, 0.46, dm)) * 0.22 * chase;

  vec3 dCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(id.x * 0.45 + id.y * 0.35 + t * 0.9));
  vec3 col = dCol * (outerRim * 1.25 + innerRim + halo + crossL + fill) * (0.65 + 0.55 * chase);
  col += mix(uColorSpark.rgb, vec3(1.0), 0.52) * (outerRim * glint * 1.15);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
