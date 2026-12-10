/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D Isometric Voxel Cube Field with rising/falling neon-edged wave",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "topColor", "TYPE": "color", "DEFAULT": [0.15, 0.18, 0.25, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.2 + audioBass * 0.25;

  vec2 iso = vec2(uv.x * 1.7320508 - uv.y, uv.x * 1.7320508 + uv.y) * gridScale;
  vec2 cell = floor(iso);
  vec2 f = fract(iso);

  float distGrid = length(cell / gridScale);
  float wave = sin(distGrid * 4.0 - tLoop) * cos(cell.x * 0.3 + tLoop * 0.5) * waveHeight;
  wave += beat * 0.4 * sin(cell.y * 0.5);

  float sideA = f.x;
  float sideB = f.y;
  float sideC = 1.0 - (f.x + f.y);

  float edge = min(min(abs(f.x), abs(f.y)), abs(1.0 - f.x - f.y));
  float glow = (0.035 * edgeGlow) / (edge + 0.02);

  vec3 faceLighting = topColor.rgb;
  if (f.x + f.y > 1.0) {
    faceLighting *= 0.45;
  } else if (f.x > f.y) {
    faceLighting *= 0.7;
  }

  float h = fract(hueShift + wave * 0.4 + distGrid * 0.15);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  vec3 dynamicEdge = mix(edgeColor.rgb, rainbow, 0.55);

  vec3 col = faceLighting + dynamicEdge * glow * (1.0 + abs(wave));
  col *= smoothstep(2.5, 0.4, distGrid);

  gl_FragColor = vec4(clamp(col, 0.0, 1.5), 1.0);
}
