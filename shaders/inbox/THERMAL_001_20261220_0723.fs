/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Inferno Thermography Heat Field",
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
  vec3 c0 = vec3(0.01, 0.01, 0.15);
  vec3 c1 = vec3(0.45, 0.05, 0.55);
  vec3 c2 = vec3(0.90, 0.25, 0.15);
  vec3 c3 = vec3(0.98, 0.85, 0.25);
  vec3 c4 = vec3(1.0, 1.0, 0.95);
  float s = t * 4.0;
  if (s < 1.0) return mix(c0, c1, s);
  if (s < 2.0) return mix(c1, c2, s - 1.0);
  if (s < 3.0) return mix(c2, c3, s - 2.0);
  return mix(c3, c4, s - 3.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float bass = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float temp = 0.0;
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ang = fi * 1.57079 + t * 0.5;
    vec2 dir = vec2(cos(ang), sin(ang));
    temp += sin(dot(p, dir) + t + fi) * 0.15;
  }
  temp += 0.5 * sin(length(p) * 2.0 - t * 1.5);
  temp = temp * 0.5 + 0.5 + uHeatBias + bass * 0.3;
  temp = clamp(temp, 0.0, 1.0);

  float contour = sin(temp * 31.4159);
  float cLine = smoothstep(0.85, 0.98, contour) * uContourBoost;

  float hShift = fract(temp + hueShift);
  vec3 col = inferno(hShift) + vec3(cLine * 0.6);
  col *= smoothstep(1.4, 0.2, length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
