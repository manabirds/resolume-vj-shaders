/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic Japanese Shodo calligraphy brush sweeps, ink arcs, and golden splatter (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (SHODOBRUSH)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SHODOBRUSH", "Japanese", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBrushWidth", "TYPE": "float", "DEFAULT": 0.055, "MIN": 0.015, "MAX": 0.14 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  // Enso & sweeping calligraphy arcs with bristle texture
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    vec2 p = rot2(t * (0.35 + fi * 0.18) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0) + fi) * uv;
    float r = length(p);
    float a = atan(p.y, p.x);
    float rad = 0.24 + fi * 0.14 + kick * 0.06;
    float bristle = vnoise(vec2(a * 6.0 + fi * 4.0, r * 38.0));
    float taper = smoothstep(-2.6, 2.2, a);
    float w = uBrushWidth * taper * (0.55 + bristle * 0.9);
    float stroke = smoothstep(w, w * 0.15, abs(r - rad));
    float aura = 0.008 / (abs(r - rad) + 0.012);
    vec3 sCol = mix(vec3(1.00, 0.98, 0.90), mix(vec3(1.00, 0.05, 0.55), vec3(1.00, 0.28, 0.04), mod(fi, 2.0)), 0.55);
    col += sCol * (stroke * 0.95 + aura * 0.22);
  }
  // Golden ink splatter
  vec2 sg = uv * 18.0;
  float sp = smoothstep(0.92, 0.99, hash21(floor(sg + floor(t * 2.0)))) * smoothstep(0.45, 0.05, length(fract(sg) - 0.5));
  col += vec3(1.00, 0.05, 0.55) * sp * (1.2 + hi * 2.0);
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
