/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Cube Wave Background",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "voxelScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "topColor", "TYPE": "color", "DEFAULT": [0.15, 0.2, 0.35, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Isometric coordinate transformation
  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * voxelScale;
  vec2 cell = floor(iso);
  vec2 f = fract(iso);

  // Sine height wave across isometric lattice
  float wave = sin(cell.x * 0.4 + tCirc.x * 2.0) * cos(cell.y * 0.4 + tCirc.y * 2.0) * waveHeight;
  float heightVal = wave + beat * 0.35;

  // Isometric face identification (Top, Left, Right)
  vec3 faceCol = vec3(0.04, 0.05, 0.08);
  float edge = 0.0;
  if (f.x + f.y < 1.0) {
    faceCol = topColor.rgb * (0.6 + 0.4 * heightVal); // Top face
    edge = min(f.x, min(f.y, 1.0 - (f.x + f.y)));
  } else {
    if (f.x > f.y) {
      faceCol = vec3(0.08, 0.1, 0.16) * (0.5 + 0.3 * heightVal); // Right face
    } else {
      faceCol = vec3(0.05, 0.06, 0.11) * (0.5 + 0.3 * heightVal); // Left face
    }
    edge = min(1.0 - f.x, min(1.0 - f.y, (f.x + f.y) - 1.0));
  }

  // Crisp luminous neon cube edges
  float glow = smoothstep(0.08, 0.01, edge) * edgeGlow;
  vec3 col = faceCol + edgeColor.rgb * glow * (0.8 + 0.4 * sin(cell.x * 0.5 + t));

  // Vignette to keep layer clean behind foreground graphics
  col *= smoothstep(1.3, 0.4, length(uv));
  col = clamp(col / (1.0 + col * 0.15), 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
