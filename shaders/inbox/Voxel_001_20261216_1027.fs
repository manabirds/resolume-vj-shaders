/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] }
  ]
}*/
// Fast analytical 2.5D isometric coordinate calculation
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);

  // Camera tilt and pan
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * gridScale;
  vec2 cellId = floor(iso);
  vec2 f = fract(iso);

  // Seamless wave displacement per voxel
  float dist = length(cellId * 0.18);
  float wave = sin(dist - tLoop * 2.0) + cos(cellId.x * 0.35 + tLoop);
  wave *= waveHeight * (1.0 + beat * 0.6);

  // Isometric face identification (Top, Left, Right)
  float edgeDist = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float isTop = step(f.y, 1.0 - f.x);
  
  // 3D Shading for isometric cube faces
  vec3 faceShading = mix(vec3(0.08, 0.09, 0.12), vec3(0.22, 0.24, 0.28), isTop);
  faceShading *= (0.6 + 0.4 * sin(wave * 1.5));

  // Glowing wireframe borders
  float neonEdge = smoothstep(0.08, 0.01, edgeDist);
  float depthFade = smoothstep(gridScale * 1.6, 0.0, length(uv * gridScale));
  
  vec3 edgeCol = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(wave + tLoop));
  vec3 col = faceShading + edgeCol * neonEdge * edgeGlow * depthFade;
  
  // Soft vignette so background never crowds foreground graphics
  col *= smoothstep(1.3, 0.3, length(uv));
  col = mix(col, col.gbr, hueShift);

  gl_FragColor = vec4(col, 1.0);
}
