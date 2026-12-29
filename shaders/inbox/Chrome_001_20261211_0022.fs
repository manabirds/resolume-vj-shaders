/*{
  "DESCRIPTION": "Chrome_001 - Full-bleed liquid mercury chrome wave reflections v3 with sharp neon horizon specular (clean replacement for broken Chrome)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Chrome", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.5, "MAX": 6.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorRimA", "TYPE": "color", "DEFAULT": [0.18, 0.94, 1.0, 1.0] },
    { "NAME": "uColorRimB", "TYPE": "color", "DEFAULT": [0.96, 0.24, 0.86, 1.0] },
    { "NAME": "uColorSpec", "TYPE": "color", "DEFAULT": [1.0, 0.92, 0.72, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  // Liquid metallic warp layers
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p.x += 0.48 / fi * sin(fi * p.y * 1.15 + t * 0.9 + fi);
    p.y += 0.48 / fi * cos(fi * p.x * 1.05 - t * 0.82 - fi * 0.6);
  }

  float wave = sin(p.x * 1.8 + p.y * 1.4 - t * 1.2);
  float crest = exp(-abs(wave) * 9.5);
  float spec = pow(max(0.0, cos(p.y * 2.6 - p.x * 1.3 + t * 1.5)), 12.0);
  float chromeBand = 0.5 + 0.5 * sin(p.y * 4.5 + wave * 3.0);
  float edgeSheen = exp(-abs(sin(p.x * 2.4 - p.y * 1.9)) * 12.0);

  vec3 metalBase = mix(vec3(0.28, 0.34, 0.46), vec3(0.92, 0.96, 1.0), smoothstep(0.25, 0.85, chromeBand));
  vec3 col = metalBase * (0.28 + 0.65 * crest);
  col += uColorRimA.rgb * edgeSheen * 0.92;
  col += uColorRimB.rgb * pow(1.0 - chromeBand, 3.0) * 0.68;
  col += uColorSpec.rgb * spec * (0.95 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
