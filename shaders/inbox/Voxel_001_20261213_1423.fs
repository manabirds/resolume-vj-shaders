/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "neonColorA", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "neonColorB", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridDensity;
  vec2 cellId = floor(iso);
  vec2 f = fract(iso);

  float wave = sin(length(cellId * 0.28) - t + beat * 0.5) * waveHeight;
  float heightVal = 0.5 + 0.5 * wave;

  float edgeDist = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float wire = 0.03 / (max(edgeDist, 0.002) + 0.035);

  vec3 faceNorm = vec3(0.0, 0.0, 1.0);
  if (f.x > f.y) faceNorm = vec3(0.7, -0.4, 0.6);
  else faceNorm = vec3(-0.7, 0.4, 0.6);
  vec3 lightDir = normalize(vec3(0.5, 0.8, 1.0));
  float shade = clamp(dot(normalize(faceNorm), lightDir) * 0.7 + 0.3, 0.15, 1.0);

  vec3 baseMat = vec3(0.04, 0.05, 0.07) * shade;
  vec3 neon = mix(neonColorA.rgb, neonColorB.rgb, 0.5 + 0.5 * sin(cellId.x * 0.2 + cellId.y * 0.2 + t + hueShift * 6.283));
  vec3 col = baseMat + neon * wire * edgeGlow * (0.7 + 0.5 * heightVal);

  col = col / (1.0 + col * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
