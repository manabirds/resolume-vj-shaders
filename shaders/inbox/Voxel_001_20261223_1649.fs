/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 2.5D isometric voxel wave background for Layer 2.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 22.0, "MIN": 8.0, "MAX": 45.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(audioBass);
  
  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gridUV = iso * uv * gridScale;
  vec2 cellId = floor(gridUV);
  vec2 f = fract(gridUV);
  
  float dCenter = length(cellId / gridScale);
  float wave = sin(dCenter * 4.0 - loop * 2.0) * waveHeight * (1.0 + 0.4 * bass);
  
  float faceShade = 0.2;
  if (f.x + f.y < 1.0) {
    faceShade = (f.x > f.y) ? 0.45 : 0.75;
  } else {
    faceShade = (f.x > f.y) ? 0.35 : 0.95;
  }
  
  float border = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float edge = smoothstep(0.08, 0.01, border) * edgeGlow;
  
  vec3 baseMatte = vec3(0.04, 0.06, 0.09) * faceShade * (1.0 + wave * 0.4);
  vec3 neonCyan = vec3(0.0, 0.95, 1.0);
  vec3 neonPink = vec3(1.0, 0.1, 0.6);
  vec3 edgeCol = mix(neonCyan, neonPink, sin(dCenter * 3.0 - loop + hueShift * 6.2831853) * 0.5 + 0.5);
  
  vec3 col = baseMatte + edgeCol * edge * 1.6;
  gl_FragColor = vec4(col, 1.0);
}
