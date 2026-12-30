/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Blistering thermal plumes churn upward beneath an overhead infrared scanner, slicing turbulent heat domes into glowing violet-to-incandescent isotherm contours across the entire viewport.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 infernoRamp(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.0, 0.0, 0.04);
  vec3 c1 = vec3(0.3, 0.05, 0.5);
  vec3 c2 = vec3(0.75, 0.15, 0.35);
  vec3 c3 = vec3(0.98, 0.55, 0.08);
  vec3 c4 = vec3(1.0, 0.96, 0.65);
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.5) return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
  float bass = shapeAudio(uAudioLow) * 1.5 + shapeAudio(audioBass) * 1.2;

  vec2 p = uv * uScale;
  p.y -= t * 0.5;

  float f = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    vec2 q = p + vec2(sin(p.y * 1.5 + t), cos(p.x * 1.5 + t * 0.8)) * 0.4;
    f += a * (0.5 + 0.5 * sin(dot(q, vec2(1.7, 2.3))));
    p = rot * p * 1.9;
    a *= 0.5;
  }

  f = clamp(f + uHeatBias + bass * 0.35, 0.0, 1.0);
  float contours = abs(fract(f * 14.0) - 0.5);
  float contourLine = smoothstep(0.12, 0.0, contours) * uContourBoost;

  vec3 col = infernoRamp(f);
  col += vec3(contourLine * 0.7, contourLine * 0.85, contourLine);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
