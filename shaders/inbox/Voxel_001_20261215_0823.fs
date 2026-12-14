/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 26.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0);
  float t = (loopTime / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.5 + audioBass * 0.5;

  // Isometric coordinate transformation
  mat2 isoMat = mat2(1.73205, 1.0, -1.73205, 1.0);
  vec2 isoUV = isoMat * (uv * gridDensity);
  vec2 cellId = floor(isoUV);
  vec2 cellUV = fract(isoUV) - 0.5;

  // Sine height wave
  float distOrigin = length(cellId / gridDensity);
  float h = sin(distOrigin * 3.5 - t * 2.0) * cos(cellId.x * 0.35 + t) * waveHeight;
  h += beat * 0.4;

  // Isometric Cube Top/Left/Right Shading
  vec3 faceShade = vec3(0.0);
  float dCenter = length(cellUV);
  float edge = 0.0;

  if (cellUV.y > abs(cellUV.x) * 0.577) {
    faceShade = vec3(0.45); // Top
  } else if (cellUV.x < 0.0) {
    faceShade = vec3(0.25); // Left
  } else {
    faceShade = vec3(0.12); // Right
  }

  edge = smoothstep(0.48, 0.42, max(abs(cellUV.x), abs(cellUV.y)));
  float rim = smoothstep(0.42, 0.47, max(abs(cellUV.x), abs(cellUV.y)));

  vec3 cubeCol = faceShade * (1.0 + h * 0.4);
  vec3 glowCol = neonColor.rgb * rim * edgeGlow * (1.2 + beat);

  vec3 finalCol = cubeCol + glowCol;
  finalCol *= smoothstep(1.6, 0.2, length(uv)); // Smooth circular vignetting

  gl_FragColor = vec4(finalCol, 1.0);
}
