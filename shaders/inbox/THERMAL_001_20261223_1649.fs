/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic thermography heatmap with isotherm contours",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec3 inferno(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.001, 0.001, 0.015);
  vec3 c1 = vec3(0.25, 0.05, 0.55);
  vec3 c2 = vec3(0.75, 0.15, 0.45);
  vec3 c3 = vec3(0.98, 0.55, 0.12);
  vec3 c4 = vec3(0.98, 0.98, 0.65);
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.5) return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  vec2 p = uv * uScale;

  float f = 0.5 + 0.25 * sin(p.x * 2.0 + tCirc.x) * cos(p.y * 2.0 + tCirc.y);
  f += 0.25 * sin(dot(p, vec2(1.4, -1.2)) + tCirc.y * 1.5);
  float dCenter = length(uv);
  f += exp(-dCenter * 3.5) * 0.45;
  f += shapeAudio(uAudioLow) * 0.4 * exp(-dCenter * 2.5);
  f += uHeatBias;
  f = clamp(f, 0.0, 1.0);

  vec3 col = inferno(f);
  float contour = abs(fract(f * 12.0 - 0.5) - 0.5) / (fwidth(f * 12.0) + 0.001);
  float cMask = 1.0 - clamp(contour, 0.0, 1.0);
  col += vec3(cMask * uContourBoost);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
