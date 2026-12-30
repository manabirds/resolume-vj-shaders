/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Buoyant convective heat plumes bloom across the full frame in rich thermographic gradients ringed by razor-sharp glowing isotherm contour lines.",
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
  vec3 c0 = vec3(0.0, 0.05, 0.2);
  vec3 c1 = vec3(0.35, 0.0, 0.5);
  vec3 c2 = vec3(0.85, 0.15, 0.2);
  vec3 c3 = vec3(1.0, 0.6, 0.0);
  vec3 c4 = vec3(1.0, 1.0, 0.8);
  
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.5) return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  float T = 0.0;
  vec2 shift = vec2(sin(tLoop * 0.7), cos(tLoop * 0.5));
  
  T += sin(p.x * 2.0 + shift.y) * cos(p.y * 2.0 + shift.x) * 0.3;
  T += sin(p.x * 4.2 - tLoop + p.y * 1.5) * 0.2;
  T += cos(length(p - shift * 0.6) * 3.5 - tLoop * 1.2) * 0.25;
  T = T * 0.5 + 0.5 + uHeatBias + kick * 0.35;
  T = clamp(T, 0.0, 1.0);
  
  vec3 ramp = inferno(T);
  
  float contourDist = fract(T * 12.0);
  float contour = 1.0 - smoothstep(0.0, 0.09, abs(contourDist - 0.5));
  ramp += vec3(1.0) * contour * uContourBoost;
  
  gl_FragColor = vec4(ramp, 1.0);
}
