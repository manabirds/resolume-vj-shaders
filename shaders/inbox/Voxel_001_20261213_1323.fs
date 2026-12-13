/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonEdge", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "edgeColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.4;
  
  mat2 iso = mat2(1.0, 0.57735, -1.0, 0.57735);
  vec2 isoUV = iso * uv * gridScale;
  vec2 cell = floor(isoUV);
  vec2 f = fract(isoUV);
  
  vec2 cPos = cell / gridScale;
  float dist = length(cPos);
  float wave = sin(dist * 5.0 - tLoop * 2.0) * cos(cPos.x * 3.0 + tLoop);
  wave += beat * sin(dist * 8.0);
  
  vec3 faceNorm = vec3(0.0, 1.0, 0.0);
  float faceShade = 0.85;
  if (f.x + f.y < 1.0) {
    faceShade = (f.x > f.y) ? 0.45 : 0.65;
    faceNorm = (f.x > f.y) ? vec3(1.0, 0.0, 0.0) : vec3(0.0, 0.0, 1.0);
  }
  
  float edgeDist = min(min(f.x, 1.0 - f.x), min(f.y, 1.0 - f.y));
  float edge = smoothstep(0.08, 0.0, edgeDist);
  
  vec3 cBase = 0.5 + 0.5 * cos(vec3(hueShift * 6.28 + wave * waveHeight * 2.0) + vec3(0.0, 2.0, 4.0));
  vec3 lit = cBase * faceShade * (0.4 + 0.6 * (wave * 0.5 + 0.5));
  
  vec3 neon = edgeColor.rgb * edge * neonEdge * (1.2 + wave * 0.4);
  vec3 col = lit * 0.35 + neon;
  col *= smoothstep(1.4, 0.3, dist);
  
  col = col / (1.0 + col * 0.3);
  gl_FragColor = vec4(col, 1.0);
}
