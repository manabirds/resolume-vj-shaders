/*{
  "DESCRIPTION": "KATAKANARAIN v3 - Cyber katakana-inspired procedural glyph matrix rain in neon cyan, sakura, and gold",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KATAKANARAIN", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 20.0, "MIN": 10.0, "MAX": 32.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float kataGlyph(vec2 f, float seed) {
  vec2 p = f - 0.5;
  float d = 1.0;
  float s1 = step(0.35, fract(seed * 3.1));
  float s2 = step(0.4, fract(seed * 7.7));
  float s3 = step(0.45, fract(seed * 13.3));
  float s4 = step(0.3, fract(seed * 19.9));

  if (s1 > 0.5) d = min(d, max(abs(p.x), abs(p.y) - 0.34));
  if (s2 > 0.5) d = min(d, max(abs(p.y - 0.22), abs(p.x) - 0.32));
  if (s3 > 0.5) d = min(d, abs(p.x + p.y * 0.65) * 0.8 + max(0.0, abs(p.y) - 0.34));
  if (s4 > 0.5) d = min(d, max(abs(p.y + 0.14), abs(p.x) - 0.28));
  return exp(-d * 24.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 grid = uv * uColumns;
  vec2 id = floor(grid);
  vec2 f = fract(grid);

  float colRand = hash21(vec2(id.x, 1.7));
  float speed = 2.2 + colRand * 3.8;
  float drop = fract((id.y * 0.085) + t * speed * 0.12 + colRand * 4.0);
  float trail = exp(-drop * 4.2);
  float head = exp(-drop * 22.0);

  float glyphSeed = hash21(id + floor(t * 1.4));
  float glyph = kataGlyph(f, glyphSeed);

  vec3 cyan = vec3(0.18, 0.92, 0.88);
  vec3 sakura = vec3(1.0, 0.36, 0.68);
  vec3 col = mix(cyan, sakura, step(0.68, colRand)) * glyph * (0.22 + 0.95 * trail)
           + vec3(0.95, 1.0, 0.98) * glyph * head * 1.45;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
