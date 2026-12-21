/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Dynamic thermography heat-map and isotherm contours [Layer4 / Main Visual Loop]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 ironbow(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.03, 0.02, 0.18);
  vec3 c1 = vec3(0.42, 0.05, 0.68);
  vec3 c2 = vec3(0.86, 0.16, 0.32);
  vec3 c3 = vec3(0.98, 0.62, 0.05);
  vec3 c4 = vec3(1.0, 0.98, 0.75);
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.50) return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.50) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

vec3 rgbHue(vec3 c, float h) {
  vec3 k = vec3(0.57735, 0.57735, 0.57735);
  float cosA = cos(h * 6.2831853);
  return c * cosA + cross(k, c) * sin(h * 6.2831853) + k * dot(k, c) * (1.0 - cosA);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(tLoop), sin(tLoop)) * 0.8;

  vec2 p = uv * uScale;
  float f = sin(p.x + tCirc.x) * cos(p.y + tCirc.y);
  p += vec2(sin(p.y * 1.5 + tCirc.y), cos(p.x * 1.5 + tCirc.x)) * 0.6;
  f += 0.5 * sin(p.x * 2.1 - tCirc.y) * cos(p.y * 2.1 + tCirc.x);
  p += vec2(cos(p.y * 2.8 + tCirc.x), sin(p.x * 2.8 - tCirc.y)) * 0.3;
  f += 0.25 * sin(p.x * 4.2 + tCirc.x * 1.5);

  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float T = clamp((f * 0.45 + 0.5) + uHeatBias + kick * 0.35, 0.0, 1.0);

  float iso = abs(fract(T * 12.0) - 0.5) / max(fwidth(T * 12.0), 0.001);
  float contour = (1.0 - smoothstep(0.0, 1.2, iso)) * uContourBoost;

  vec3 col = ironbow(T) + vec3(contour * 0.75);
  col = rgbHue(col, hueShift);
  col = col / (col + vec3(0.7));
  gl_FragColor = vec4(col, 1.0);
}
