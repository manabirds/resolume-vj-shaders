/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "waveHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cubeShading", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float t = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  mat2 iso = mat2(1.0, -0.57735, 1.0, 0.57735);
  vec2 gridUV = iso * uv * gridScale;
  vec2 id = floor(gridUV);
  vec2 gv = fract(gridUV) - 0.5;

  vec2 cellCenter = (id + 0.5) / gridScale;
  float wave = sin(cellCenter.x * 3.0 + cos(t) * 2.0) * cos(cellCenter.y * 3.0 + sin(t) * 2.0);
  wave += beat * 0.3 + audioBass * 0.4;
  float h = wave * waveHeight;

  float f1 = step(0.0, gv.x + gv.y);
  float f2 = step(0.0, gv.x - gv.y);
  float faceShade = mix(0.4, 0.75, f1);
  faceShade = mix(faceShade, 1.0, f2 * (1.0 - f1));

  float edge = 1.0 - smoothstep(0.42, 0.48, max(abs(gv.x), abs(gv.y)));
  float border = smoothstep(0.44, 0.48, max(abs(gv.x), abs(gv.y)));

  vec3 baseNeon = hsv2rgb(vec3(fract(0.5 + hueShift + h * 0.2), 0.85, 0.95));
  vec3 matteFace = vec3(0.04, 0.06, 0.08) * faceShade * cubeShading;
  vec3 col = matteFace + baseNeon * border * edgeGlow * (1.0 + beat * 0.4);

  col = col / (1.0 + col * 0.25);
  gl_FragColor = vec4(col, 1.0);
}
