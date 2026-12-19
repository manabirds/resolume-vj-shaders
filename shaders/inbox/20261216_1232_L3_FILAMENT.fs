/*{
  "DESCRIPTION": "Branching plasma filaments and electric arc discharge veins on pitch-black background (Layer 3 overlay).",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "FILAMENT"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y) * 2.0 - 1.0;
}

float ridgedMultifractal(vec2 p, float t, float tightness) {
  float sum = 0.0;
  float amp = 0.55;
  float freq = 1.0;
  vec2 warp = vec2(0.0);

  for (int i = 0; i < 4; i++) {
    vec2 q = p * freq + warp + vec2(t * 0.25, -t * 0.18);
    float n = 1.0 - abs(noise(q));
    n = pow(clamp(n, 0.0, 1.0), tightness);
    sum += n * amp;
    warp += vec2(noise(q + 3.1), noise(q - 2.7)) * 0.45;
    freq *= 2.05;
    amp *= 0.52;
  }
  return sum;
}

vec3 acesFilm(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Optional radial symmetry folding
  float sym = floor(uSymmetry + 0.5);
  vec2 p = uv;
  if (sym > 1.5) {
    float r = length(p);
    float a = atan(p.y, p.x);
    float seg = TAU / sym;
    a = mod(a, seg) - seg * 0.5;
    a = abs(a);
    p = vec2(cos(a), sin(a)) * r;
  }

  p *= uScale;

  // Domain-warped ridged multifractal plasma veins
  float spark = 1.0 + uAudioHigh * 1.4;
  float ridge = ridgedMultifractal(p, t, uTightness);

  // Electric arc color ramp
  vec3 arcCol = mix(vec3(0.15, 0.45, 1.0), vec3(0.85, 0.35, 1.0), clamp(ridge * 1.4, 0.0, 1.0));
  arcCol = mix(arcCol, vec3(1.0, 0.96, 1.0), smoothstep(0.45, 0.95, ridge));

  vec3 col = acesFilm(arcCol * ridge * 2.2 * spark);

  // Black-floor clipping & luma-derived alpha
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float mask = smoothstep(0.015, 0.06, luma);
  col *= mask;

  float alpha = uAlphaMode ? clamp(luma * mask, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
