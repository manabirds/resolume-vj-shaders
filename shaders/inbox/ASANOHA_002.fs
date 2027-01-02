/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "ASANOHA_002: Asanoha v4 Gold-Lacquer Prism with faceted metallic triangular hemp-leaf relief shading, rich crimson-obsidian lacquer base, sweeping specular champagne bar, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ASANOHA", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sheen Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Tile Scale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.2, "MAX": 7.5 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float sc = uScale - uAudioBass * 0.35;
  vec2 p = uv * sc;
  vec2 gv = fract(p) - 0.5;
  vec2 ag = abs(gv);

  // Classic crisp Asanoha hemp-leaf triangular facets
  float dOuter = min(0.5 - ag.x, 0.5 - ag.y);
  float dDiag = min(abs(ag.x - ag.y), abs(ag.x + ag.y - 0.5)) * 0.7071;
  float dCross = min(ag.x, ag.y);
  float dLine = min(dOuter, min(dDiag, dCross));

  float facetId = step(ag.y, ag.x) + step(0.5, ag.x + ag.y) * 2.0;
  float sheen = 0.5 + 0.5 * sin((uv.x * 4.5 + uv.y * 2.5) - t * 2.2 + facetId * 1.4);
  vec3 gold = vec3(1.62, 1.24, 0.30);
  vec3 crimson = vec3(1.22, 0.14, 0.14);
  vec3 darkLac = vec3(0.05, 0.014, 0.014);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  float lw = max(px * sc * 2.2, 0.018);
  float lineM = 1.0 - smoothstep(0.0, lw, dLine - 0.010);
  vec3 facetCol = mix(darkLac, crimson * 0.55, smoothstep(0.2, 0.9, sheen) * (0.4 + 0.2 * facetId));
  vec3 col = mix(facetCol, gold * (0.95 + 0.35 * sheen) * hiBoost, lineM);
  col += gold * exp(-dLine * 28.0) * 0.32 * sheen * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
