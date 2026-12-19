/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hyper-flashy cyber Katakana & neon glyph digital rain with strobe heads (InfernoGold).",
  "CREDIT": "VJ Rich Text Shader Pack (KATAKANARAIN)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "KATAKANARAIN", "Japanese", "RichText", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 24.8, "MIN": 8.0, "MAX": 42.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x),
    u.y
  );
}

float fbm4(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  for (int i = 0; i < 4; i++) {
    v += a * vnoise(p);
    p = rot2(0.62) * p * 2.05 + vec2(1.7, 3.1);
    a *= 0.5;
  }
  return v;
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

vec3 acesFilm(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float katakanaGlyph(vec2 f, float id) {
  // Procedural stylized katakana strokes inside a cell
  vec2 p = f - 0.5;
  float h1 = hash21(vec2(id, 1.3));
  float h2 = hash21(vec2(id, 5.7));
  float h3 = hash21(vec2(id, 9.1));
  float d = sdSeg(p, vec2(-0.28, 0.25 * (h1 - 0.3)), vec2(0.28, 0.22));
  d = min(d, sdSeg(p, vec2(0.22 * (h2 - 0.5), 0.28), vec2(-0.24 * (h3 - 0.2), -0.32)));
  if (h1 > 0.45) d = min(d, sdSeg(p, vec2(-0.24, -0.05), vec2(0.24, -0.08)));
  if (h2 > 0.55) d = min(d, sdSeg(p, vec2(-0.22, 0.22), vec2(-0.22, -0.25)));
  return smoothstep(0.085, 0.025, d);
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec2 g = uv * vec2(uColumns, uColumns * 0.85);
  vec2 cid = floor(g);
  vec2 f = fract(g);
  float colSpd = 0.6 + hash21(vec2(cid.x, 2.7)) * 1.8;
  float streamY = cid.y + t * colSpd * 4.5;
  float trail = fract(streamY * 0.09 + hash21(vec2(cid.x, 8.1)));
  float head = smoothstep(0.92, 1.0, trail);
  float tail = pow(trail, 3.2);
  float glyph = katakanaGlyph(f, cid.x * 31.0 + cid.y * 7.0 + floor(t * 5.0 * colSpd));
  vec3 col = mix(vec3(1.00, 0.28, 0.04), vec3(1.00, 0.82, 0.10), hash21(vec2(cid.x, 11.4))) * glyph * tail * (1.1 + mid * 1.4);
  col += mix(vec3(1.00, 0.98, 0.90), vec3(1.00, 0.05, 0.55), 0.35) * glyph * head * (2.2 + hi * 2.5);
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
