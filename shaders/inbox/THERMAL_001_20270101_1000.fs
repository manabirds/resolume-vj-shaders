/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer4 / Main Visual] Full-frame aerial infrared imagery charts churning heat plumes mapped along a volcanic thermal ramp, carved into razor topographic isotherm contour lines that shift fluidly as buoyant eddies swell and cool.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 infernoRamp(float t) {
  t = clamp(t, 0.0, 1.0);
  vec3 c0 = vec3(0.05, 0.05, 0.2);
  vec3 c1 = vec3(0.4, 0.08, 0.55);
  vec3 c2 = vec3(0.85, 0.25, 0.15);
  vec3 c3 = vec3(1.0, 0.75, 0.1);
  vec3 c4 = vec3(1.0, 1.0, 0.9);
  
  if (t < 0.25) return mix(c0, c1, t * 4.0);
  if (t < 0.5) return mix(c1, c2, (t - 0.25) * 4.0);
  if (t < 0.75) return mix(c2, c3, (t - 0.5) * 4.0);
  return mix(c3, c4, (t - 0.75) * 4.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5) * 0.4;
  
  vec2 p = uv * uScale;
  float field = 0.0;
  const int OCTAVES = 5;
  for (int i = 1; i <= OCTAVES; i++) {
    float fi = float(i);
    field += sin(p.x * fi + t * 0.8 + fi * 1.3) * cos(p.y * fi - t * 0.6 + fi * 0.9) / fi;
    p = p * 1.3 + vec2(0.4, 0.3);
  }
  field = field * 0.5 + 0.5 + uHeatBias + kick * 0.3;
  field = clamp(field, 0.0, 1.0);
  
  // Topographic isotherm contour bands
  float contour = fract(field * 10.0);
  float line = abs(contour - 0.5) / max(fwidth(contour), 1e-4);
  float isoLines = smoothstep(1.0, 0.0, line * 0.15) * uContourBoost;
  
  vec3 col = infernoRamp(field) + vec3(isoLines * 0.45);
  gl_FragColor = vec4(col, 1.0);
}
