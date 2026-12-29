/*{
  "DESCRIPTION": "KANJINEON v3 - Layered neon kanji-radical frame glyphs with pulsing crimson-cyan light tubes and street glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KANJINEON", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(0.0001, dot(ba, ba)), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float dMain = 10.0;
  // Stylized geometric radical inspired by 「光 / 電 / 波」 symmetry
  dMain = min(dMain, sdSeg(uv, vec2(-0.34,  0.04), vec2( 0.34,  0.04)));
  dMain = min(dMain, sdSeg(uv, vec2( 0.0,  -0.02), vec2( 0.0,   0.38)));
  dMain = min(dMain, sdSeg(uv, vec2(-0.22,  0.18), vec2(-0.12,  0.34)));
  dMain = min(dMain, sdSeg(uv, vec2( 0.22,  0.18), vec2( 0.12,  0.34)));
  dMain = min(dMain, sdSeg(uv, vec2(-0.12,  0.04), vec2(-0.26, -0.34)));
  dMain = min(dMain, sdSeg(uv, vec2( 0.12,  0.04), vec2( 0.12, -0.30)));
  dMain = min(dMain, sdSeg(uv, vec2( 0.12, -0.30), vec2( 0.34, -0.30)));

  float dFrame = abs(max(abs(uv.x) - 0.52, abs(uv.y) - 0.44));
  float flicker = 0.78 + 0.22 * sin(t * 9.0 + sin(t * 23.0));
  float tube = exp(-dMain * 36.0) + exp(-dMain * 9.5) * 0.42;
  float frameTube = exp(-dFrame * 34.0) + exp(-dFrame * 10.0) * 0.3;

  vec3 sakuraNeon = vec3(1.0, 0.24, 0.52);
  vec3 cyanNeon = vec3(0.16, 0.9, 1.0);
  vec3 warmGold = vec3(1.0, 0.82, 0.35);

  float sweep = 0.5 + 0.5 * sin(uv.y * 12.0 - t * 3.0);
  vec3 col = mix(sakuraNeon, warmGold, 0.35 * sweep) * tube * 1.4 * flicker
           + cyanNeon * frameTube * 0.95;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
