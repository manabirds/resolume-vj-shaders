/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sweeping diagonally across deep parallax layers of cosmic dust, ridged ionized gas filaments illuminate dense nebular clouds seeded with crisp twinkling stardust across the entire frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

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
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float amp = 0.5;
  mat2 m = rot(0.55);
  for (int i = 0; i < 5; i++) {
    v += amp * noise(p);
    p = m * p * 2.02;
    amp *= 0.5;
  }
  return v;
}

vec3 cosPalette(float t, float h) {
  return 0.5 + 0.5 * cos(6.28318 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.68, 0.55, 0.15) + h));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 drift = vec2(cos(loopT), sin(loopT)) * 0.45;
  vec2 p = uv * uScale + drift;

  float bass = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
  float baseGas = fbm(p + vec2(0.2, -0.3));
  float ridgeGas = fbm(rot(0.78) * p * 1.4 - drift * 0.5);
  float filament = pow(1.0 - abs(ridgeGas * 2.0 - 1.0), 3.0);

  float gasField = clamp(baseGas * uDensity + filament * (1.2 + bass * 0.8), 0.0, 3.0);
  vec3 col = cosPalette(gasField * 0.4 + baseGas * 0.2, hueShift);
  col *= (0.2 + 0.8 * gasField);

  vec2 starGrid = p * 18.0;
  vec2 id = floor(starGrid);
  vec2 gv = fract(starGrid) - 0.5;
  float starRnd = hash21(id);
  if (starRnd > 0.82) {
    float blink = sin(loopT * 3.0 + starRnd * 6.283) * 0.5 + 0.5;
    float d = length(gv - (vec2(starRnd, fract(starRnd * 17.3)) - 0.5) * 0.6);
    float star = smoothstep(0.08, 0.005, d) * blink * uStarfield;
    col += vec3(0.85, 0.95, 1.0) * star * (1.0 + bass * 1.5);
  }

  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
