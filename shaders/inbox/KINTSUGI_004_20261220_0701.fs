/*{
  "DESCRIPTION": "Japanese Kintsugi ceramic fractures repaired with glowing molten gold and electric neon seams (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (KINTSUGI)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "KINTSUGI", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.4, "MIN": 1.5, "MAX": 10.0 },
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
  vec2 p = uv * uScale + vec2(fbm4(uv * 3.0 + t * 0.15) * 0.45);
  vec2 n = floor(p), f = fract(p);
  float md1 = 8.0, md2 = 8.0;
  vec2 cid = vec2(0.0);
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = vec2(float(x), float(y));
      vec2 o = vec2(hash21(n + g), hash21(n + g + 17.3));
      o = 0.5 + 0.42 * sin(t * 0.7 + TAU * o);
      float d = length(g + o - f);
      if (d < md1) { md2 = md1; md1 = d; cid = n + g; }
      else if (d < md2) { md2 = d; }
    }
  }
  float edge = md2 - md1;
  float crack = 0.016 / (edge + 0.008);
  float goldPulse = 0.65 + 0.35 * sin(hash21(cid) * 20.0 + t * 3.0);
  vec3 ceramic = vec3(0.03, 0.04, 0.07) * (0.7 + 0.5 * hash21(cid)) + vec3(1.00, 0.28, 0.04) * 0.08 * (1.0 - md1);
  vec3 gold = mix(vec3(1.0, 0.72, 0.15), vec3(1.00, 0.05, 0.55), 0.5) * crack * (0.85 + kick * 1.5) * goldPulse;
  vec3 spark = vec3(1.00, 0.98, 0.90) * smoothstep(0.03, 0.0, edge) * (0.6 + hi * 1.8);
  gl_FragColor = vec4(acesFilm(ceramic + gold + spark), 1.0);
}
