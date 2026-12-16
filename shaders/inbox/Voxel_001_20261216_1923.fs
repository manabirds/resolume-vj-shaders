/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed 3D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 0.85, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.3;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  
  // Isometric 2.5D coordinate projection
  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridScale * 0.5;
  vec2 cell = floor(iso);
  vec2 f = fract(iso);
  
  // Height wave simulation per voxel column
  float wave = sin(cell.x * 0.4 + cos(t) * 1.5) + cos(cell.y * 0.4 + sin(t) * 1.5) + beat * 0.5;
  float h = (wave * 0.5 + 0.5) * waveHeight;
  
  // Hexagonal isometric cube face detection
  float faceTop = step(f.x + f.y, 1.0);
  float faceRight = step(f.y, f.x);
  
  vec3 faceColor = vec3(0.04, 0.05, 0.07);
  if (faceTop > 0.5) {
    faceColor = vec3(0.18, 0.22, 0.26) * (h + 0.4); // Top face light
  } else if (faceRight > 0.5) {
    faceColor = vec3(0.10, 0.12, 0.15) * (h + 0.3); // Right face mid
  } else {
    faceColor = vec3(0.05, 0.06, 0.08) * (h + 0.2); // Left face dark
  }
  
  // Isometric neon edge distance
  float edgeDist = min(min(abs(f.x), abs(f.y)), abs(1.0 - (f.x + f.y)));
  float edge = 0.025 / (edgeDist + 0.025);
  
  vec3 nCol = neonColor.rgb;
  if (hueShift > 0.01) {
    nCol = mix(nCol, nCol.brg, hueShift);
  }
  
  vec3 finalCol = faceColor + nCol * edge * (h + 0.3) * edgeGlow;
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.25;
  
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
