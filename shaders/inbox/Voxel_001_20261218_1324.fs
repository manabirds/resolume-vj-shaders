/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D Isometric Voxel Wave",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float t = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  // Isometric projection grid transform
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * (gridDensity * 0.5);
  vec2 id = floor(iso);
  vec2 p = fract(iso) - 0.5;
  
  float wave = sin(t + id.x * 0.4 + id.y * 0.4 + audioBass * 1.5) * waveHeight;
  
  // Hexagon face test
  float topFace = step(abs(p.x + p.y), 0.4);
  float leftFace = step(p.x, 0.0) * (1.0 - topFace);
  float rightFace = step(0.0, p.x) * (1.0 - topFace);
  
  vec3 col = vec3(0.02);
  col += vec3(0.08, 0.1, 0.15) * topFace * (1.2 + wave);
  col += vec3(0.03, 0.05, 0.08) * leftFace;
  col += vec3(0.05, 0.07, 0.11) * rightFace;
  
  // Wireframe / Neon Edges
  float edge = smoothstep(0.48, 0.5, max(abs(p.x), abs(p.y)));
  vec3 neon = vec3(0.0, 0.8, 1.0);
  neon = mix(neon, vec3(1.0, 0.0, 0.8), sin(id.x * 0.2 + hueShift * tau) * 0.5 + 0.5);
  
  col += neon * edge * (0.8 + wave * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
