/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "uWaveHeight", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uNeonEdge", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  mat2 isoMat = mat2(1.0, -0.57735, 0.0, 1.1547);
  vec2 p = isoMat * (uv * uGridScale);
  vec2 i_p = floor(p);
  vec2 f_p = fract(p);

  float distOrigin = length(i_p / uGridScale * 2.0);
  float wave = sin(distOrigin * 4.0 - t) * uWaveHeight;
  wave += pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.8;

  // Determine top, left, right isometric face
  vec3 faceCol = vec3(0.0);
  float edge = 0.0;
  if (f_p.x + f_p.y < 1.0) {
    if (f_p.y > f_p.x) {
      faceCol = vec3(0.12, 0.14, 0.2); // Left face
      edge = min(f_p.x, min(f_p.y, 1.0 - (f_p.x + f_p.y)));
    } else {
      faceCol = vec3(0.05, 0.06, 0.09); // Right face (darker)
      edge = min(f_p.x, min(f_p.y, 1.0 - (f_p.x + f_p.y)));
    }
  } else {
    faceCol = vec3(0.28, 0.32, 0.42); // Top face (brightest)
    vec2 inv = 1.0 - f_p;
    edge = min(inv.x, min(inv.y, (f_p.x + f_p.y) - 1.0));
  }

  float edgeGlow = (0.015 * uNeonEdge) / (edge + 0.012);
  vec3 neon = 0.5 + 0.5 * cos(distOrigin * 2.5 + t + vec3(0.0, 2.0, 4.0) + hueShift * 6.2831);
  vec3 col = faceCol * (0.8 + 0.3 * wave) + neon * edgeGlow;

  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
