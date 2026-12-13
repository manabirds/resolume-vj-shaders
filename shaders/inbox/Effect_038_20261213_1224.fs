/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscope & Chromatic Video Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "kaleidoSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "lensDistort", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = texUV - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Kaleidoscopic angle mirror folding
  float r = length(p);
  float a = atan(p.y, p.x) + t * 0.4;
  float sector = 6.2831853 / kaleidoSides;
  a = abs(mod(a, sector) - 0.5 * sector);

  // Radial lens distortion and audio zoom
  r = pow(r, 1.0 + lensDistort * 0.5) / (zoomWarp + beat * 0.25);
  vec2 kP = vec2(cos(a), sin(a)) * r;
  kP.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 uv = kP + 0.5;

  // RGB Chromatic Aberration Sampling
  vec2 dir = normalize(uv - 0.5 + vec2(0.001));
  float split = chromaSplit * (1.0 + beat * 1.2);

  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(uv + dir * split, 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(uv - dir * split, 0.0, 1.0));

  vec3 col = vec3(cR.r, cG.g, cB.b);
  col = clamp(col / (1.0 + col * 0.1), 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
