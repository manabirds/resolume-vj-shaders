/*{
  "DESCRIPTION": "Japanese Shippo (Seven Treasures) interlocking circle prism kaleidoscope with chromatic sheen (ShogunRed).",
  "CREDIT": "VJ Japanese Shader Pack (SHIPPO)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SHIPPO", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.2, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec2 p = rot2(t * 0.14) * uv * uScale + vec2(t * 0.3, -t * 0.2);
  vec2 f1 = fract(p) - 0.5;
  vec2 f2 = fract(p + 0.5) - 0.5;
  float r1 = abs(length(f1) - 0.5);
  float r2 = abs(length(f2) - 0.5);
  float d = min(r1, r2);
  float petal = smoothstep(0.5, 0.0, length(f1)) * smoothstep(0.5, 0.0, length(f2));
  float glow = 0.018 / (d + 0.009);
  vec3 col = mix(vec3(1.00, 0.14, 0.24) * 0.25, vec3(1.00, 0.80, 0.16), petal) * (0.6 + 0.4 * sin(length(uv) * 8.0 - t * 3.0));
  col += mix(vec3(0.00, 0.88, 1.00), vec3(1.00, 0.95, 0.85), hi) * glow * (0.55 + mid * 1.1);
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
