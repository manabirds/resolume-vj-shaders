/*{
  "DESCRIPTION": "Cyber Ukiyo-e Great Wave with layered indigo neon crests, crimson sun disc, and golden spray (SakuraFoil).",
  "CREDIT": "VJ Japanese Shader Pack (UKIYOEWAVE)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "UKIYOEWAVE", "Japanese", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.05, "MAX": 0.5 },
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
  // Rising sun & sky
  float sun = smoothstep(0.29, 0.27, length(uv - vec2(0.0, 0.18)));
  vec3 col = mix(vec3(0.03, 0.05, 0.14), vec3(0.14, 0.06, 0.22), clamp(uv.y + 0.5, 0.0, 1.0));
  col = mix(col, mix(vec3(1.0, 0.16, 0.22), vec3(1.00, 0.82, 0.30), 0.35) * (1.1 + kick * 0.9), sun);
  // 6 layered Ukiyo-e waves
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float base = 0.08 - fi * 0.13;
    float w = sin(uv.x * (3.5 + fi * 0.9) - t * (1.2 + fi * 0.25) + fi * 1.4) * (uWaveHeight * (0.7 + kick * 0.6));
    w += cos(uv.x * 8.5 + t * 2.0 + fi) * 0.035;
    float yDiff = uv.y - (base + w);
    float body = smoothstep(0.015, -0.015, yDiff);
    float foam = smoothstep(0.032, 0.0, abs(yDiff));
    vec3 wCol = mix(vec3(1.00, 0.45, 0.72) * 0.35, vec3(0.02, 0.10, 0.34), fi / 6.0);
    col = mix(col, wCol, body);
    col += mix(vec3(0.75, 0.30, 1.00), vec3(1.00, 0.82, 0.30), hi) * foam * (0.95 + kick * 1.2);
  }
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
