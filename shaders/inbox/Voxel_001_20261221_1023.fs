/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed Isometric Voxel Field (Layer 2 Background)",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cubeScale", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "neonEdge", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float audioKick = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  // Isometric Hexagonal Grid coordinates
  vec2 p = uv * cubeScale;
  const mat2 iso = mat2(1.0, 0.577350269, -1.0, 0.577350269);
  vec2 h = iso * p;
  vec2 f = fract(h) - 0.5;
  vec2 id = floor(h);

  // Undulating Wave Elevation
  float wave = sin(dot(id, vec2(0.25, 0.35)) + t) * cos(length(id * 0.1) - t * 0.5);
  wave *= waveHeight * (1.0 + audioKick * 0.4);

  // Facet Shading: Top / Left / Right
  float shade = 0.35;
  if (f.x > f.y && f.x > -f.y) shade = 0.85;
  else if (f.y > f.x && f.y > -f.x) shade = 0.55;

  // Neon Cube Wireframe Edges
  float edge = smoothstep(0.06, 0.01, min(abs(f.x), min(abs(f.y), abs(f.x - f.y))));
  vec3 edgeCol = 0.5 + 0.5 * cos(wave * 2.0 + hueShift * 6.28 + vec3(0.0, 2.0, 4.0));

  vec3 col = vec3(shade * 0.25) * (0.8 + wave * 0.4);
  col += edgeCol * edge * neonEdge * 1.5;

  // Soft vignette so background never drowns Layer 2 logos
  col *= smoothstep(1.3, 0.4, length(uv));
  gl_FragColor = vec4(col, 1.0);
}
