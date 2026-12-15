/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 0.95, 1.0] }
  ]
}*/
// Fast analytical 2.5D isometric hex-grid
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tc = vec2(cos(t), sin(t));

  // Isometric transformation
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale * 0.5;
  vec2 id = floor(iso);
  vec2 f = fract(iso);

  // Continuous smooth undulating wave height for each voxel column
  float dist = length((id / gridScale) * 2.0);
  float wave = sin(dist * 3.0 - t) * cos(id.x * 0.4 + tc.x) * waveHeight;
  wave += audioBass * 0.35 * sin(id.y * 0.5 + t);

  // Hexagonal isometric faces determination (Top, Left, Right)
  float edge = 0.0;
  vec3 faceShade = vec3(0.0);
  if (f.x + f.y < 1.0) {
    faceShade = vec3(0.85); // Top bright face
    edge = min(f.x, min(f.y, 1.0 - f.x - f.y));
  } else {
    if (f.x > f.y) {
      faceShade = vec3(0.5); // Right face
      edge = min(1.0 - f.x, f.x - f.y);
    } else {
      faceShade = vec3(0.3); // Left face
      edge = min(1.0 - f.y, f.y - f.x);
    }
  }

  float wireframe = smoothstep(0.06, 0.0, edge);
  vec3 voxelTint = 0.5 + 0.5 * cos(hueShift * 6.2831853 + wave * 2.0 + vec3(0.0, 2.094, 4.188));
  voxelTint = mix(primaryColor.rgb, voxelTint, 0.6);

  // Dark architectural base + glowing neon cube edges
  vec3 col = faceShade * (0.12 + 0.15 * wave) * voxelTint;
  col += voxelTint * wireframe * edgeGlow * (1.2 + 0.3 * wave);

  // Soft center fade to sit cleanly behind central logos
  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
