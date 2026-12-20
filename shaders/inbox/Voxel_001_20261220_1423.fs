/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer2 / Background] Analytical 2.5D Isometric Voxel Cube Field",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "edgeIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "cubeColor", "TYPE": "color", "DEFAULT": [0.1, 0.6, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * pulse;
  
  // Isometric 2.5D Hexagonal transform
  vec2 iso = vec2(uv.x * 1.7320508 + uv.y, -uv.x * 1.7320508 + uv.y) * 0.5 * gridScale;
  vec2 id = floor(iso);
  vec2 gv = fract(iso) - 0.5;
  
  // Height wave mapped to cell coordinate
  float distGrid = length(id * 0.15);
  float height = sin(distGrid - t * 2.0) * 0.35 + sin(id.x * 0.3 + t) * 0.2 + beat * 0.25;
  
  // Hexagon facet division (Top, Left, Right faces)
  float a = atan(gv.y, gv.x);
  float face = 0.0;
  vec3 faceShade = vec3(0.0);
  
  if (gv.y > 0.0 && abs(gv.x) * 1.7320508 < gv.y + 0.5) {
    face = 1.0; // Top face
    faceShade = vec3(0.4, 0.45, 0.5) * (1.0 + height * 0.5);
  } else if (gv.x < 0.0) {
    face = 2.0; // Left face
    faceShade = vec3(0.18, 0.2, 0.25);
  } else {
    face = 3.0; // Right face
    faceShade = vec3(0.08, 0.1, 0.13);
  }
  
  // Crisp neon edges
  float edge = smoothstep(0.48, 0.43, max(abs(gv.x) * 0.866025 + abs(gv.y) * 0.5, abs(gv.y)));
  float neonLine = 1.0 - edge;
  
  // Neon palette (Cyan / Magenta / Amber)
  vec3 neonCol = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0) + id.x * 0.1);
  neonCol = mix(neonCol, cubeColor.rgb, 0.4);
  
  vec3 col = faceShade * edge + neonCol * neonLine * edgeIntensity;
  
  // Vignette
  col *= smoothstep(1.3, 0.4, length(uv));
  
  gl_FragColor = vec4(col, 1.0);
}
