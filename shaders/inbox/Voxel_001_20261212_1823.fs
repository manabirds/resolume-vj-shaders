/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Isometric Voxel Wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "ambientLight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.8, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridScale * 0.5;
  vec2 cellId = floor(iso);
  vec2 f = fract(iso);

  float dCenter = length(cellId / gridScale);
  float wave = sin(dCenter * 4.0 - t * 2.0) * waveHeight;
  wave += pulse * 0.4 * sin(cellId.x * 0.5 + cellId.y * 0.5);

  float face = 0.0;
  float shade = ambientLight;
  vec2 eDist = min(f, 1.0 - f);
  float edge = min(eDist.x, eDist.y);

  if (f.x > f.y) {
    face = 1.0; 
    shade += 0.4;
  } else {
    face = 2.0;
    shade += 0.15;
  }
  shade += wave * 0.15;

  vec3 cubeBase = vec3(0.1, 0.12, 0.16) * shade;
  float edgeLine = smoothstep(0.08, 0.01, edge) * edgeGlow;

  vec3 eCol = edgeColor.rgb;
  if (hueShift > 0.0) eCol = mix(eCol, eCol.gbr, hueShift);

  vec3 finalCol = cubeBase + eCol * edgeLine * (1.0 + pulse * 0.6);
  finalCol *= smoothstep(1.3, 0.2, length(uv));

  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
