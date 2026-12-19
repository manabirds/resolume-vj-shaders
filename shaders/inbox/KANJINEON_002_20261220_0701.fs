/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Ultra-flashy stroke-order-free Kanji neon typography '神 (GOD)' with RGB glitch, chrome bevel, and shockwave halo (ShogunRed).",
  "CREDIT": "VJ Rich Text Shader Pack (KANJINEON)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "KANJINEON", "Japanese", "RichText", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGlitch", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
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

float kanjiSDF(vec2 p) {
  float d = 10.0;
  d = min(d, sdSeg(p, vec2(-0.34, 0.34), vec2(-0.14, 0.34))); d = min(d, sdSeg(p, vec2(-0.24, 0.34), vec2(-0.24, -0.38))); d = min(d, sdSeg(p, vec2(-0.36, 0.08), vec2(-0.12, 0.08))); d = min(d, sdSeg(p, vec2(0.02, 0.24), vec2(0.36, 0.24))); d = min(d, sdSeg(p, vec2(0.02, -0.10), vec2(0.36, -0.10))); d = min(d, sdSeg(p, vec2(0.02, 0.24), vec2(0.02, -0.10))); d = min(d, sdSeg(p, vec2(0.36, 0.24), vec2(0.36, -0.10))); d = min(d, sdSeg(p, vec2(0.19, 0.42), vec2(0.19, -0.42)));
  return d;
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  // Kinetic 3D tilt + beat zoom + cyber slice glitch
  vec2 p = uv / (0.82 + kick * 0.22);
  p = rot2(sin(t * 0.8) * 0.12) * p;
  float band = floor(p.y * 24.0 + t * 8.0);
  if (hash21(vec2(band, floor(t * 10.0))) > 0.82) p.x += (hash21(vec2(band, 3.7)) - 0.5) * uGlitch * (1.0 + hi * 3.0);

  // Chromatic RGB split + 3D extruded bevel echo
  float sp = 0.014 + kick * 0.025;
  float dR = kanjiSDF(p + vec2(sp, 0.0));
  float dG = kanjiSDF(p);
  float dB = kanjiSDF(p - vec2(sp, 0.0));
  float dBack = kanjiSDF(p + vec2(0.035, -0.035));

  float coreR = smoothstep(0.048, 0.018, dR) + 0.014 / (dR + 0.01);
  float coreG = smoothstep(0.048, 0.018, dG) + 0.014 / (dG + 0.01);
  float coreB = smoothstep(0.048, 0.018, dB) + 0.014 / (dB + 0.01);
  float scan = 0.65 + 0.35 * sin(p.y * 70.0 - t * 14.0);
  vec3 textCol = vec3(coreR, coreG, coreB) * mix(vec3(1.00, 0.14, 0.24), vec3(1.00, 0.80, 0.16), 0.5 + 0.5 * sin(p.x * 4.0 + t * 2.0)) * scan;
  textCol += vec3(0.00, 0.88, 1.00) * smoothstep(0.055, 0.01, dBack) * 0.75;
  textCol += vec3(1.00, 0.95, 0.85) * smoothstep(0.024, 0.005, dG) * (1.1 + hi * 1.6);

  // Cyber diamond frame + shockwave ring
  float frame = abs(max(abs(p.x), abs(p.y)) - 0.54);
  float ring = abs(length(p) - fract(t * 0.45) * 0.95);
  vec3 fx = vec3(1.00, 0.80, 0.16) * (0.008 / (frame + 0.008)) + vec3(0.00, 0.88, 1.00) * (0.006 / (ring + 0.01)) * (0.4 + kick * 1.4);

  vec3 col = acesFilm(textCol + fx);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
