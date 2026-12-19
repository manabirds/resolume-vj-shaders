/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Japanese Sakura cherry blossom storm with glowing petals and gold dust (InfernoGold).",
  "CREDIT": "VJ Japanese Shader Pack (SAKURA)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "SAKURA", "Japanese", "Layer3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 12.0 },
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

float sakuraPetal(vec2 p) {
  p.x *= 1.35;
  float r = length(p);
  float a = atan(p.y, p.x);
  float shape = 0.24 * (0.75 + 0.25 * cos(a * 2.0)) - 0.06 * exp(-pow((a - 1.57) * 5.0, 2.0));
  return r - shape;
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float hi = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  for (int layer = 0; layer < 4; layer++) {
    float fl = float(layer) + 1.0;
    vec2 p = uv * (uDensity * (0.6 + fl * 0.35));
    p.x -= t * (0.7 + fl * 0.35) + sin(p.y * 0.5 + t) * 0.5;
    p.y += t * (0.45 + fl * 0.2);
    vec2 id = floor(p);
    vec2 f = fract(p) - 0.5;
    float h = hash21(id + fl * 13.7);
    if (h > 0.35) {
      f -= (vec2(hash21(id + 3.1), hash21(id + 7.9)) - 0.5) * 0.45;
      f = rot2(t * (1.2 + h * 2.0) + h * TAU) * f;
      float d = sakuraPetal(f / (0.65 + 0.5 * h));
      float fill = smoothstep(0.03, -0.02, d);
      float glow = 0.012 / (max(d, 0.0) + 0.014);
      vec3 pCol = mix(vec3(1.0, 0.42, 0.72), vec3(1.0, 0.88, 0.96), h);
      col += (pCol * fill * 0.85 + mix(pCol, vec3(1.00, 0.05, 0.55), 0.4) * glow * (0.35 + mid * 0.9)) / fl;
    }
  }
  col += vec3(1.00, 0.05, 0.55) * hi * 0.25 * exp(-length(uv) * 2.0);
  col = acesFilm(col);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
