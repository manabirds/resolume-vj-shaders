/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 30.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 0.9, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  // Isometric transformation matrix (30 deg skew)
  mat2 iso = mat2(1.0, 0.57735027, -1.0, 0.57735027);
  vec2 p = iso * (uv * gridScale);
  
  vec2 cellId = floor(p);
  vec2 f = fract(p);
  
  // Wave propagation height
  float distGrid = length(cellId * 0.15);
  float wave = sin(distGrid * 2.8 - tCirc.x * 2.5 + tCirc.y * 1.5) * waveHeight * (1.0 + audioBass * 0.5);
  
  // Analytical Hex/Isometric 3D faces: Top, Left, Right
  // Rhombus decomposition inside cell
  vec3 faceShade = vec3(0.08); // Matte dark baseline
  vec3 edgeCol = vec3(0.0);
  
  float edgeDist = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float wire = smoothstep(0.08, 0.0, edgeDist);
  
  if (f.x + f.y < 1.0) {
    // Top face
    faceShade = vec3(0.24 + wave * 0.08);
  } else {
    // Slanted side faces
    faceShade = (f.x > f.y) ? vec3(0.12 + wave * 0.04) : vec3(0.18 + wave * 0.06);
  }
  
  vec3 neon = neonColor.rgb;
  if(hueShift > 0.01) {
    neon = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.094, 4.188));
  }
  
  edgeCol = neon * wire * edgeGlow * (1.0 + wave * 0.6);
  vec3 finalCol = faceShade + edgeCol;
  
  // Depth shading from center outward
  finalCol *= smoothstep(1.6, 0.2, length(uv));
  
  gl_FragColor = vec4(finalCol, 1.0);
}
