/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Japanese Asanoha (hemp leaf) neon laser lattice with audio-reactive energy waves (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (ASANOHA)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "ASANOHA", "Japanese", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.7, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.018, "MIN": 0.005, "MAX": 0.05 },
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
  vec2 p = rot2(sin(t * 0.15) * 0.25) * uv * uScale;
  vec2 r = vec2(1.0, 1.73205);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 ap = abs(gv);
  // Asanoha star ribs (6-way symmetry)
  float dHex = abs(max(dot(ap, normalize(vec2(1.0, 1.73205))), ap.x) - 0.5);
  float dSpoke1 = sdSeg(ap, vec2(0.0), vec2(0.5, 0.28867));
  float dSpoke2 = sdSeg(ap, vec2(0.0), vec2(0.0, 0.57735));
  float dInner = sdSeg(ap, vec2(0.1667, 0.28867), vec2(0.5, 0.0));
  float d = min(min(dHex, dInner), min(dSpoke1, dSpoke2));
  float wave = 0.5 + 0.5 * sin(length(uv) * 10.0 - t * 3.5 + atan(uv.y, uv.x) * 3.0);
  float line = uGlow / (d + 0.008);
  vec3 col = mix(vec3(1.00, 0.28, 0.04), vec3(1.00, 0.82, 0.10), wave) * line * (0.55 + kick * 1.3);
  col += vec3(1.00, 0.05, 0.55) * smoothstep(0.75, 1.0, wave) * (0.01 / (d + 0.005)) * (0.6 + mid * 1.4);
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma) * smoothstep(1.25, 0.78, abs(uv.x));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
