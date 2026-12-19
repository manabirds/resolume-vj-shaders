/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Festival LED marquee emblem & cyber neon frame with strobe chasing lights (IndigoGold).",
  "CREDIT": "VJ Rich Text Shader Pack (FESTIVALSIGN)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "FESTIVALSIGN", "RichText", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 4.5 },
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
  vec2 ap = abs(uv);
  // Dual neon festival framing banner + diagonal racing chevron stripes
  float boxOuter = abs(max(ap.x - 0.72, ap.y - 0.36));
  float boxInner = abs(max(ap.x - 0.64, ap.y - 0.28));
  float inBand = step(0.28, ap.y) * step(ap.y, 0.36) * step(ap.x, 0.72);
  float chev = smoothstep(0.3, 0.7, sin((ap.x * 26.0 - t * 8.0)) * 0.5 + 0.5);
  float glow = (0.012 / (boxOuter + 0.008)) + (0.010 / (boxInner + 0.008));
  // Corner diamond starbursts
  vec2 cp = ap - vec2(0.72, 0.36);
  float star = 0.008 / (abs(cp.x) * abs(cp.y) * 18.0 + length(cp) * 0.35 + 0.01);
  vec3 col = mix(vec3(0.08, 0.28, 0.88), vec3(0.00, 0.90, 1.00), 0.5 + 0.5 * sin(uv.x * 4.0 - t * 2.5)) * glow * (0.75 + kick * 1.4);
  col += vec3(1.00, 0.78, 0.22) * inBand * chev * (0.9 + mid * 1.2) + vec3(0.92, 0.96, 1.00) * star * (0.45 + kick * 1.2);
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
