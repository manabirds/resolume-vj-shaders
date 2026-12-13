/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D Isometric Voxel Cube Wave Field",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "cubeMatte", "TYPE": "color", "DEFAULT": [0.08, 0.09, 0.14, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  // Isometric transformation
  vec2 p = uv * gridScale;
  vec2 iso = vec2(p.x * 1.7320508 - p.y, p.x * 1.7320508 + p.y) * 0.5;
  vec2 cell = floor(iso);
  vec2 f = fract(iso);
  
  // Wave undulation mapped on circle for loop
  float distOrigin = length(cell * 0.15);
  float h = sin(distOrigin * 3.0 - loopAngle) * cos(cell.x * 0.2 + loopAngle * 0.5) * waveHeight;
  h += beatPulse * 0.25 * sin(distOrigin * 5.0);
  
  // Analytical Hexagonal Cube Face Identification (Isometric projection)
  float edge = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float diag = abs(f.x - f.y);
  float lineMask = smoothstep(0.08, 0.02, min(edge, diag));
  
  // 3-Face directional shading
  float shade = 0.2;
  if (f.x > f.y && (1.0 - f.x) > f.y) {
    shade = 0.85; // Top face (lightest)
  } else if (f.x > f.y) {
    shade = 0.5;  // Right face
  } else {
    shade = 0.3;  // Left face
  }
  
  // Base ambient matte face
  vec3 faceCol = cubeMatte.rgb * shade * (1.0 + 0.4 * h);
  
  // Neon glowing cube borders
  vec3 neon = mix(neonColor.rgb, vec3(1.0, 0.2, 0.8), sin(h * 2.0 + loopAngle) * 0.5 + 0.5);
  vec3 col = faceCol + neon * lineMask * edgeGlow * (0.8 + 0.4 * beatPulse);
  
  // Depth atmospheric attenuation towards edges
  float vignette = smoothstep(1.3, 0.2, length(uv));
  col *= vignette;
  
  if (hueShift > 0.001) {
    col = mix(col, col.brg, hueShift);
  }
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
