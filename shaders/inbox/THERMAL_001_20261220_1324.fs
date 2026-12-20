/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Dynamic Thermography Isotherm Map",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 inferno(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.001, 0.001, 0.015);
  vec3 c1 = vec3(0.18, 0.04, 0.42);
  vec3 c2 = vec3(0.58, 0.15, 0.40);
  vec3 c3 = vec3(0.89, 0.41, 0.15);
  vec3 c4 = vec3(0.98, 0.87, 0.35);
  if (t < 0.25) return mix(c0, c1, t / 0.25);
  if (t < 0.5) return mix(c1, c2, (t - 0.25) / 0.25);
  if (t < 0.75) return mix(c2, c3, (t - 0.5) / 0.25);
  return mix(c3, c4, (t - 0.75) / 0.25);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  vec2 rot = vec2(cos(t), sin(t));

  vec2 p = uv * uScale;
  float f = 0.0;
  mat2 m = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    vec2 q = p + rot * 0.4;
    f += 0.5 * sin(q.x * 1.5 + cos(q.y * 1.8 + t));
    p = m * p * 1.5;
  }
  f = 0.5 + 0.5 * f;
  float audioB = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.4;
  float temp = clamp(f + uHeatBias + audioB * (1.0 - length(uv) * 0.8), 0.0, 1.0);

  float iso = 0.5 + 0.5 * cos(temp * 37.69911);
  iso = smoothstep(0.7, 1.0, iso) * uContourBoost;

  vec3 col = inferno(fract(temp + hueShift));
  col += iso * vec3(0.9, 0.95, 1.0) * (0.4 + 0.6 * temp);
  gl_FragColor = vec4(col, 1.0);
}
