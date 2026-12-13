/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cubeNeonColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "topFaceLight", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.1, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  mat2 iso = mat2(1.0, 0.57735027, -1.0, 0.57735027);
  vec2 pos = iso * uv * gridScale;
  vec2 cell = floor(pos);
  vec2 f = fract(pos);

  float wave = sin(dot(cell, vec2(0.5, 0.3)) + t) * cos(cell.x * 0.4 - t);
  wave *= waveHeight * (1.0 + beat * 0.4);

  float edgeX = abs(f.x - 0.5);
  float edgeY = abs(f.y - 0.5);
  float border = max(edgeX, edgeY);
  float line = smoothstep(0.48, 0.5, border);

  float top = step(f.x, 1.0 - f.y) * topFaceLight;
  float left = step(1.0 - f.y, f.x) * step(f.x, f.y) * 0.25;
  float right = step(f.y, f.x) * 0.4;

  vec3 faceShading = vec3(0.08, 0.1, 0.13) + vec3(top + left + right) * (0.35 + wave * 0.15);
  vec3 neon = cubeNeonColor.rgb * line * edgeGlow * (1.2 + beat * 0.6);

  vec3 col = faceShading + neon;
  col = col / (1.0 + col * 0.4);

  gl_FragColor = vec4(col, 1.0);
}
