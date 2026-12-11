/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "altColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * gridScale;
  vec2 cellId = floor(iso);
  vec2 f = fract(iso);

  float distOrigin = length(cellId / gridScale);
  float wave = sin(distOrigin * 3.5 - loopAngle + beat * 1.5) * waveHeight;
  float altWave = cos(cellId.x * 0.3 + cellId.y * 0.3 + loopAngle * 2.0);

  float diag = f.x + f.y;
  int face = 0;
  if (diag > 1.0) {
    face = (f.x > f.y) ? 1 : 2;
  }

  vec3 faceColor = vec3(0.04, 0.04, 0.06);
  float faceShading = 0.5;
  if (face == 0) {
    faceShading = 0.9 + 0.2 * sin(wave);
  } else if (face == 1) {
    faceShading = 0.45 + 0.15 * altWave;
  } else {
    faceShading = 0.25;
  }

  vec2 edgeDist = abs(f - 0.5);
  float border = max(edgeDist.x, edgeDist.y);
  float edgeLine = smoothstep(0.44, 0.49, border) + smoothstep(0.04, 0.0, abs(diag - 1.0));

  vec3 baseNeon = mix(neonColor.rgb, altColor.rgb, 0.5 + 0.5 * sin(cellId.x * 0.2 + hueShift * 6.2831853));
  vec3 col = faceColor * faceShading + baseNeon * edgeLine * edgeGlow * (0.8 + 0.6 * beat);
  col += baseNeon * smoothstep(1.5, 0.0, distOrigin) * 0.2;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
