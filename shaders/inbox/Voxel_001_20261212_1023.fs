/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.65, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.7 + 0.3);

  mat2 iso = mat2(1.0, -1.0, 0.57735, 0.57735);
  vec2 gridUV = iso * (uv * gridDensity);
  gridUV.y += sin(tLoop) * 2.0;
  vec2 id = floor(gridUV);
  vec2 f = fract(gridUV) - 0.5;

  float wave = sin(id.x * 0.35 + tLoop * 2.0) * cos(id.y * 0.35 + tLoop) * waveHeight;
  wave += beat * 0.25 * sin(length(id) * 0.4 - tLoop * 3.0);

  float dX = abs(f.x) - 0.46;
  float dY = abs(f.y) - 0.46;
  float border = max(dX, dY);

  vec3 faceShade = vec3(0.03, 0.04, 0.06);
  if (f.x + f.y > 0.0) {
    faceShade *= (f.x > f.y) ? 1.6 : 0.8;
  } else {
    faceShade *= 2.2;
  }

  float edge = (0.012 * edgeGlow) / (abs(border) + 0.015);
  float colMix = 0.5 + 0.5 * sin(id.x * 0.2 + id.y * 0.2 + hueShift * 6.2831853 + wave * 2.0);
  vec3 neon = mix(primaryColor.rgb, accentColor.rgb, colMix);

  vec3 col = faceShade + neon * edge * (0.8 + wave * 0.5 + beat * 0.5);
  float depthVignette = smoothstep(1.6, 0.2, length(uv));
  col *= depthVignette;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
