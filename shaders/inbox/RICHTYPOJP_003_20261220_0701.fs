/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Ultra-rich metallic/hologram festival typography 'TRANCE' with laser god-rays, chrome sheen & RGB echo (InfernoGold).",
  "CREDIT": "VJ Rich Text Shader Pack (RICHTYPOJP)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "RICHTYPOJP", "RichText", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uChroma", "TYPE": "float", "DEFAULT": 0.018, "MIN": 0.0, "MAX": 0.08 },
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

float sdGlyph(vec2 p, int ch) {
  float d = 10.0;
  // Geometric neon font SDFs: 0=R,1=A,2=V,3=E,4=H,5=Y,6=P,7=C,8=B,9=T,10=O,11=K,12=S,13=N
  if (ch == 0) { // R
    d = min(d, sdSeg(p, vec2(-0.3,-0.45), vec2(-0.3,0.45)));
    d = min(d, sdSeg(p, vec2(-0.3,0.45), vec2(0.25,0.45)));
    d = min(d, sdSeg(p, vec2(0.25,0.45), vec2(0.25,0.02)));
    d = min(d, sdSeg(p, vec2(0.25,0.02), vec2(-0.3,0.02)));
    d = min(d, sdSeg(p, vec2(-0.05,0.02), vec2(0.3,-0.45)));
  } else if (ch == 1) { // A
    d = min(d, sdSeg(p, vec2(-0.32,-0.45), vec2(0.0,0.45)));
    d = min(d, sdSeg(p, vec2(0.0,0.45), vec2(0.32,-0.45)));
    d = min(d, sdSeg(p, vec2(-0.18,-0.06), vec2(0.18,-0.06)));
  } else if (ch == 2) { // V
    d = min(d, sdSeg(p, vec2(-0.32,0.45), vec2(0.0,-0.45)));
    d = min(d, sdSeg(p, vec2(0.0,-0.45), vec2(0.32,0.45)));
  } else if (ch == 3) { // E
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(0.3,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.0), vec2(0.22,0.0)));
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(0.3,-0.45)));
  } else if (ch == 4) { // H
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(0.28,-0.45), vec2(0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.0), vec2(0.28,0.0)));
  } else if (ch == 5) { // Y
    d = min(d, sdSeg(p, vec2(-0.3,0.45), vec2(0.0,0.02)));
    d = min(d, sdSeg(p, vec2(0.3,0.45), vec2(0.0,0.02)));
    d = min(d, sdSeg(p, vec2(0.0,0.02), vec2(0.0,-0.45)));
  } else if (ch == 6) { // P
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(0.26,0.45)));
    d = min(d, sdSeg(p, vec2(0.26,0.45), vec2(0.26,0.02)));
    d = min(d, sdSeg(p, vec2(0.26,0.02), vec2(-0.28,0.02)));
  } else if (ch == 7) { // C
    d = min(d, sdSeg(p, vec2(0.3,0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(-0.28,-0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(0.3,-0.45)));
  } else if (ch == 8) { // B
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(0.24,0.45)));
    d = min(d, sdSeg(p, vec2(0.24,0.45), vec2(0.24,-0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.0), vec2(0.24,0.0)));
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(0.24,-0.45)));
  } else if (ch == 9) { // T
    d = min(d, sdSeg(p, vec2(-0.32,0.45), vec2(0.32,0.45)));
    d = min(d, sdSeg(p, vec2(0.0,0.45), vec2(0.0,-0.45)));
  } else if (ch == 10) { // O
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(0.28,-0.45), vec2(0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(0.28,-0.45)));
  } else if (ch == 11) { // K
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.26,0.0), vec2(0.3,0.45)));
    d = min(d, sdSeg(p, vec2(-0.1,0.12), vec2(0.3,-0.45)));
  } else if (ch == 12) { // S
    d = min(d, sdSeg(p, vec2(0.28,0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(-0.28,0.0)));
    d = min(d, sdSeg(p, vec2(-0.28,0.0), vec2(0.28,0.0)));
    d = min(d, sdSeg(p, vec2(0.28,0.0), vec2(0.28,-0.45)));
    d = min(d, sdSeg(p, vec2(0.28,-0.45), vec2(-0.28,-0.45)));
  } else { // N
    d = min(d, sdSeg(p, vec2(-0.28,-0.45), vec2(-0.28,0.45)));
    d = min(d, sdSeg(p, vec2(-0.28,0.45), vec2(0.28,-0.45)));
    d = min(d, sdSeg(p, vec2(0.28,-0.45), vec2(0.28,0.45)));
  }
  return d;
}
float wordSDF(vec2 p) {
  float d = 10.0;
  d=min(d,sdGlyph(p-vec2(-2.0,0.0),9));d=min(d,sdGlyph(p-vec2(-1.2,0.0),0));d=min(d,sdGlyph(p-vec2(-0.4,0.0),1));d=min(d,sdGlyph(p-vec2(0.4,0.0),13));d=min(d,sdGlyph(p-vec2(1.2,0.0),7));d=min(d,sdGlyph(p-vec2(2.0,0.0),3));
  return d;
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec2 p = uv * (2.6 - kick * 0.35);
  p = rot2(sin(t * 0.7) * 0.08) * p;
  float ch = uChroma * (1.0 + kick * 2.5);
  float dR = wordSDF(p + vec2(ch, 0.0));
  float dG = wordSDF(p);
  float dB = wordSDF(p - vec2(ch, 0.0));
  // Infinite 3D tunnel echo behind text
  vec3 echo = vec3(0.0);
  for (int i = 1; i <= 5; i++) {
    float fi = float(i);
    float sc = 1.0 + fi * 0.14 + fract(t * 0.8) * 0.14;
    float de = wordSDF(p / sc);
    echo += mix(vec3(1.00, 0.28, 0.04), vec3(1.00, 0.82, 0.10), fi / 5.0) * (0.015 / (de + 0.015)) * (0.35 / fi);
  }
  float chrome = pow(0.5 + 0.5 * sin(p.y * 14.0 - t * 6.0 + p.x * 2.0), 2.0);
  vec3 core = vec3(0.035/(dR+0.015), 0.035/(dG+0.015), 0.035/(dB+0.015)) * mix(vec3(1.00, 0.28, 0.04), vec3(1.00, 0.05, 0.55), chrome);
  core += vec3(1.00, 0.98, 0.90) * smoothstep(0.075, 0.02, dG) * (1.0 + hi * 1.6);
  // Horizontal anamorphic laser streak
  float laser = exp(-abs(uv.y) * 28.0) * (0.3 + hi * 1.4);
  vec3 col = acesFilm(core + echo + vec3(1.00, 0.82, 0.10) * laser);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
