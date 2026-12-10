/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 0.85, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  vec2 iso = vec2(uv.x * 1.73205 - uv.y, uv.x * 1.73205 + uv.y) * gridScale;
  vec2 cell = floor(iso);
  vec2 f = fract(iso);
  
  float wave = sin(cell.x * 0.35 + loopT) * cos(cell.y * 0.35 + loopT * 0.75) * waveHeight;
  wave += beat * 0.4 * sin(length(cell) * 0.4 - loopT);
  
  float topFace = step(f.x + f.y, 1.0);
  float leftFace = step(f.x, f.y) * (1.0 - topFace);
  float rightFace = (1.0 - step(f.x, f.y)) * (1.0 - topFace);
  
  vec3 faceShade = topFace * vec3(0.55) + leftFace * vec3(0.25) + rightFace * vec3(0.38);
  faceShade += wave * 0.12;
  
  float edge = smoothstep(0.04, 0.01, min(f.x, min(f.y, abs(f.x + f.y - 1.0))));
  vec3 neonBase = mix(primaryColor.rgb, vec3(1.0, 0.1, 0.7), sin(cell.x * 0.2 + hueShift * 6.28) * 0.5 + 0.5);
  
  vec3 col = faceShade * vec3(0.12, 0.16, 0.22);
  col += edge * neonBase * edgeGlow * (0.8 + 0.5 * wave);
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
