/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
// Fast analytical 2.5D Isometric Hexagonal Tile Shading
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float timeCycle = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;

  vec2 p = uv * gridDensity;
  // Isometric skew transform to triangular/hex grid
  vec2 iso = vec2(p.x * 0.866025 - p.y * 0.5, p.y);
  vec2 f = fract(iso);
  vec2 id = floor(iso);

  // Hex cell orientation
  float face = 0.0;
  float edgeDist = 0.0;
  if (f.x + f.y < 1.0) {
    if (f.x > f.y) {
      face = 1.0; // Left face
      edgeDist = min(f.y, min(f.x - f.y, 1.0 - f.x));
    } else {
      face = 2.0; // Right face
      edgeDist = min(f.x, min(f.y - f.x, 1.0 - f.y));
    }
  } else {
    face = 3.0; // Top face
    edgeDist = min(1.0 - f.x, min(1.0 - f.y, (f.x + f.y) - 1.0));
  }

  // Seamless height wave animation
  float distOrigin = length(id * 0.15);
  float wave = sin(distOrigin * 3.0 - timeCycle) * cos(id.x * 0.2 + timeCycle * 0.5);
  wave += bassKick * 0.5 * sin(id.y * 0.3 + timeCycle);
  
  // 3D Directional Face Shading
  float shade = (face == 3.0) ? 0.35 : ((face == 2.0) ? 0.22 : 0.12);
  shade += (wave * waveHeight) * 0.15;

  // Neon contour edges
  float edgeWidth = 0.06;
  float edge = smoothstep(edgeWidth, 0.01, edgeDist) * edgeGlow;

  // Dynamic dual color mix
  float colorMix = 0.5 + 0.5 * sin(id.x * 0.2 + id.y * 0.2 + timeCycle + hueShift * 6.2831853);
  vec3 edgeCol = mix(neonColor.rgb, accentColor.rgb, colorMix);
  
  vec3 col = vec3(shade) * 0.4 + edge * edgeCol * (1.2 + audioMed * 0.6);

  // Vignette to keep background non-distracting for foreground
  col *= smoothstep(1.3, 0.4, length(uv));
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
