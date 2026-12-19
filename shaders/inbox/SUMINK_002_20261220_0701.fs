/*{
  "DESCRIPTION": "Japanese Suminagashi / Sumi-e flowing ink domain-warped fluid with shimmering gold leaf veins (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (SUMINK)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SUMINK", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.78, "MIN": 0.4, "MAX": 4.0 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec2 p = uv * 2.4;
  vec2 q = vec2(fbm4(p + vec2(t * 0.4, -t * 0.2)), fbm4(p + vec2(-t * 0.3, t * 0.5) + 4.1));
  vec2 r = vec2(fbm4(p + uWarp * q + vec2(1.7, 9.2) + t * 0.25), fbm4(p + uWarp * q + vec2(8.3, 2.8) - t * 0.2));
  float f = fbm4(p + (uWarp + kick * 0.8) * r);
  float inkBand = smoothstep(0.25, 0.78, f);
  float goldVein = pow(1.0 - abs(sin(f * 18.0 + q.x * 6.0)), 14.0);
  vec3 sumi = mix(vec3(0.02, 0.02, 0.04), vec3(1.00, 0.28, 0.04) * 0.55, inkBand);
  vec3 col = sumi + vec3(1.00, 0.05, 0.55) * goldVein * (1.2 + hi * 2.2) + vec3(1.00, 0.82, 0.10) * pow(r.x, 3.0) * (0.45 + kick * 0.9);
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
