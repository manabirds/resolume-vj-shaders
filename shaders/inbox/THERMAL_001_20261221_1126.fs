/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 Dynamic thermography heat-map and isotherm contours",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 inferno(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.001, 0.000, 0.015);
  vec3 c1 = vec3(0.258, 0.039, 0.407);
  vec3 c2 = vec3(0.713, 0.168, 0.372);
  vec3 c3 = vec3(0.968, 0.466, 0.125);
  vec3 c4 = vec3(0.988, 0.992, 0.643);
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.50) return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.50) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 p = uv * uScale;
  float field = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t * 0.7);
  field += sin(p.x * 1.5 - p.y * 1.8 + t * 1.2) * 0.5;
  field += cos(length(p + vec2(sin(t), cos(t)) * 0.5) * 3.0 - t * 2.0) * 0.5;
  
  float temp = clamp((field + 1.5) / 3.0 + uHeatBias + kick * 0.35, 0.0, 1.0);
  
  float contour = fract(temp * 12.0);
  float contourLine = smoothstep(0.12, 0.0, abs(contour - 0.5)) * uContourBoost;
  
  vec3 col = inferno(temp);
  col += vec3(contourLine);
  col = col / (col + vec3(0.8));
  
  gl_FragColor = vec4(col, 1.0);
}
