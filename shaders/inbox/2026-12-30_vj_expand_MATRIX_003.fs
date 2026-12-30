/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Layer 3 transparent Cyber Matrix Data Rain with glowing cyan/emerald glyph streams (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MATRIX", "CYBER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Rain Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorMix", "LABEL": "Cyan/Emerald", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}


void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 g = vec2(uv.x * 56.0, uv.y * 30.0);
  vec2 colId = vec2(floor(g.x), 0.0);
  float colRnd = hash21(colId);


  float speed = (0.65 + colRnd * 1.45) * uSpeed;
  float yScroll = g.y + TIME * speed * 6.5;
  vec2 cell = vec2(floor(g.x), floor(yScroll));
  vec2 f = fract(vec2(g.x, yScroll)) - 0.5;


  float head = fract((TIME * speed * 0.22) + colRnd);
  float distToHead = fract(uv.y + head);
  float trail = exp(-distToHead * 4.8) * (1.0 - smoothstep(0.85, 1.0, distToHead));
  float headFlash = exp(-distToHead * 32.0);


  float charSeed = hash21(cell + floor(TIME * (2.0 + colRnd * 4.0)));
  float glyph = step(0.32, charSeed) * (1.0 - smoothstep(0.18, 0.42, max(abs(f.x), abs(f.y)))) * step(0.15, abs(sin(f.x * 16.0 + charSeed * 6.28)) + abs(cos(f.y * 14.0)));


  vec3 emerald = vec3(0.08, 1.48, 0.58);
  vec3 cyan = vec3(0.08, 1.05, 1.52);
  vec3 whiteHead = vec3(1.42, 1.55, 1.45);


  vec3 baseCol = mix(emerald, cyan, uColorMix + 0.25 * sin(uv.x * 6.0));
  vec3 col = baseCol * glyph * trail * (0.85 + uAudioHigh * 0.75) * uGlowGain;
  col += whiteHead * glyph * headFlash * 1.25 * uGlowGain;


  col = 1.0 - exp(-col * 1.28);
  float luma = max(col.r, max(col.g, col.b));
  float alpha = smoothstep(0.02, 0.2, luma);


  gl_FragColor = vec4(col, alpha);
}