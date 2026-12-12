/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D Isometric Voxel Cube Field with undulating neon architectural waves.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveAmplitude", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "voxelEdgeCol", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "voxelTopCol", "TYPE": "color", "DEFAULT": [0.18, 0.22, 0.35, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float bassBump = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.4 + 0.1);

  // Isometric coordinate transformation
  mat2 isoMat = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 isoP = isoMat * (uv * gridScale);

  vec2 cellId = floor(isoP);
  vec2 cellF = fract(isoP);

  // Wave height driven by distance and seamless circular time
  vec2 cDist = cellId * 0.15;
  float dFromCenter = length(cDist);
  float height = sin(dFromCenter * 3.0 - t + bassBump) * cos(cellId.x * 0.3 + cellId.y * 0.2 + t);
  height = height * waveAmplitude;

  // Isometric rhombic cube faces subdivision
  vec3 col = vec3(0.015, 0.018, 0.025);
  float edgeDist = min(min(cellF.x, 1.0 - cellF.x), min(cellF.y, 1.0 - cellF.y));
  float edgeLine = smoothstep(0.06, 0.01, edgeDist);

  // Top / Left / Right directional shading
  float faceTop = step(0.0, height) * 0.4;
  vec3 baseCube = voxelTopCol.rgb * (0.35 + faceTop + height * 0.25);

  // Glowing neon cube boundaries
  vec3 edgeCol = mix(voxelEdgeCol.rgb, vec3(1.0, 0.2, 0.8), 0.5 + 0.5 * sin(cellId.x * 0.2 + hueShift * 6.28));
  col = baseCube + edgeCol * edgeLine * edgeGlow * (1.1 + audioHigh * 0.6);

  // Soft vignette to keep center clean for foreground logos
  col *= smoothstep(1.5, 0.2, length(uv));

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
