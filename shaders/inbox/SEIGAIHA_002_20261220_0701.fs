/*{
  "DESCRIPTION": "Japanese Seigaiha (blue ocean waves) neon-gold scalloped pattern with shimmering flow (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (SEIGAIHA)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SEIGAIHA", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.8, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.0);
  vec2 p = uv * uScale;
  p.y -= t * 0.65;
  p.x += sin(p.y * 0.6 + t) * 0.25;
  vec3 col = vec3(0.02, 0.04, 0.12);
  float bestMask = 0.0;
  for (int row = 0; row < 3; row++) {
    float fy = float(row) * 0.5;
    vec2 q = p + vec2(mod(float(row), 2.0) * 0.5, fy);
    vec2 cell = floor(q);
    vec2 f = fract(q) - vec2(0.5, 0.0);
    float d = length(f);
    if (d < 0.62) {
      float arcs = smoothstep(0.75, 0.96, abs(sin(d * PI * uRings - t * 2.2 + hash21(cell) * 6.28)));
      float rim = smoothstep(0.55, 0.61, d);
      vec3 waveCol = mix(vec3(1.00, 0.28, 0.04) * 0.22, vec3(1.00, 0.82, 0.10), arcs * (0.7 + mid * 0.8));
      waveCol += vec3(1.00, 0.05, 0.55) * rim * (0.9 + kick * 1.8);
      col = mix(col, waveCol, smoothstep(0.62, 0.57, d));
      bestMask = max(bestMask, arcs);
    }
  }
  col += vec3(1.00, 0.98, 0.90) * bestMask * kick * 0.45;
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
