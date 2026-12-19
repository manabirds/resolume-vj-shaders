/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Japanese Kumiko geometric wooden lattice transformed into precision laser filigree (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (KUMIKO)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "KUMIKO", "Japanese", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.9, "MIN": 2.0, "MAX": 14.0 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec2 p = rot2(t * 0.12) * uv * uScale;
  float d = 10.0;
  for (int i = 0; i < 3; i++) {
    vec2 q = rot2(float(i) * PI / 3.0) * p;
    float g1 = abs(fract(q.x) - 0.5);
    float g2 = abs(fract(q.x * 2.0 + 0.25) - 0.5) * 0.65;
    d = min(d, min(g1, g2));
  }
  float beam = 0.015 / (d + 0.008);
  float scan = pow(0.5 + 0.5 * sin(uv.x * 6.0 - uv.y * 6.0 - t * 4.0), 4.0);
  vec3 col = mix(vec3(1.00, 0.28, 0.04), vec3(1.00, 0.05, 0.55), scan) * beam * (0.5 + mid * 1.1) + vec3(1.00, 0.98, 0.90) * scan * beam * hi * 0.9;
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma) * smoothstep(1.25, 0.78, abs(uv.x));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
