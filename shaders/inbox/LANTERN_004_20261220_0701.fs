/*{
  "DESCRIPTION": "Japanese Matsuri glowing paper lanterns with warm vermilion-gold anamorphic bokeh flares (IndigoGold).",
  "CREDIT": "VJ Japanese Shader Pack (LANTERN)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "LANTERN", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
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
  vec3 col = vec3(0.03, 0.01, 0.05);
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    vec2 pos = vec2(
      sin(fi * 2.3 + t * 0.45) * 0.72,
      mod(fi * 0.23 + t * (0.14 + mod(fi, 3.0) * 0.05), 1.6) - 0.8
    );
    vec2 d = (uv - pos) * vec2(1.25, 0.92);
    float r = length(d);
    float ribs = 0.78 + 0.22 * sin(d.y * 55.0);
    float body = smoothstep(0.11, 0.07, r) * ribs;
    float halo = (0.045 * uGlow * (1.0 + kick * 1.1)) / (r * r + 0.025);
    float streak = exp(-abs(uv.y - pos.y) * 42.0) * exp(-abs(uv.x - pos.x) * 3.5) * 0.45;
    vec3 lCol = mix(vec3(1.0, 0.22, 0.14), vec3(1.00, 0.78, 0.22), mod(fi, 2.0) * 0.55 + mid * 0.3);
    col += lCol * (body * 1.4 + halo * 0.22 + streak);
  }
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
