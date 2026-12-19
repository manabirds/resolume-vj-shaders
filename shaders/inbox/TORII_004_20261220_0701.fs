/*{
  "DESCRIPTION": "Infinite Japanese vermilion Torii shrine gate neon tunnel rushing forward at 60fps (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (TORII)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "TORII", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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

float sdTorii(vec2 p) {
  float pillar = abs(abs(p.x) - 0.34) - 0.035;
  pillar = max(pillar, abs(p.y + 0.05) - 0.55);
  float top1 = max(abs(p.x) - 0.54, abs(p.y - 0.44 - pow(abs(p.x), 2.0) * 0.22) - 0.035);
  float top2 = max(abs(p.x) - 0.44, abs(p.y - 0.31) - 0.024);
  return min(pillar, min(top1, top2));
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.02, 0.01, 0.05) + vec3(1.00, 0.28, 0.04) * 0.14 * exp(-length(uv) * 2.2);
  for (int i = 0; i < 12; i++) {
    float z = fract(float(i) / 12.0 - t * 0.32);
    float depth = mix(0.12, 4.5, z);
    vec2 p = (uv + vec2(sin(t * 0.7 + z * 3.0) * 0.06, cos(t * 0.5) * 0.04)) * depth;
    float d = sdTorii(p);
    float fade = smoothstep(0.0, 0.15, z) * smoothstep(1.0, 0.65, z);
    float g = (uGlow * (1.0 + kick * 1.4)) / (abs(d) + 0.008);
    vec3 gateCol = mix(vec3(1.0, 0.12, 0.22), vec3(1.00, 0.05, 0.55), mod(float(i), 3.0) * 0.35);
    col += gateCol * g * fade * 0.42;
  }
  col += vec3(1.00, 0.98, 0.90) * exp(-length(uv) * 6.0) * (0.4 + hi * 1.4);
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
