/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Japanese Kamon & Chrysanthemum imperial crest neon mandala kaleidoscope (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (WAKALEIDO)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "WAKALEIDO", "Japanese", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.0);
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.35;
  float sec = TAU / uPetals;
  float ma = abs(mod(a, sec) - sec * 0.5);
  vec2 p = vec2(cos(ma), sin(ma)) * r;
  float petalD = abs(length(p - vec2(0.28 + kick * 0.08, 0.0)) - 0.16);
  float ring1 = abs(r - (0.48 + kick * 0.06));
  float ring2 = abs(r - 0.12);
  float d = min(petalD, min(ring1, ring2));
  float glow = 0.012 / (d + 0.006);
  vec3 col = mix(vec3(1.00, 0.05, 0.55), mix(vec3(1.00, 0.28, 0.04), vec3(1.00, 0.82, 0.10), mid), smoothstep(0.1, 0.55, r)) * glow * (0.65 + kick * 1.1);
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
