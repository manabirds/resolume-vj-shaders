/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic mirror folding with RGB chromatic split and BPM glitch",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * glitchAmount + audioBass * 0.15;

  float r = length(uv) * (zoomWarp + beat * 0.3);
  float a = atan(uv.y, uv.x);
  float sector = 6.2831853 / segments;
  a = mod(a + tLoop * 0.1, sector) - 0.5 * sector;
  a = abs(a);
  vec2 p = vec2(cos(a), sin(a)) * r;

  float scanline = sin(normUV.y * 120.0 + tLoop * 10.0);
  float glitchX = step(0.96, sin(normUV.y * 20.0 + tLoop * 5.0)) * beat * 0.06 * scanline;
  p.x += glitchX;

  vec2 baseUV = p + 0.5;
  float rShift = rgbSplit * (1.0 + beat * 2.0);

  float red = IMG_NORM_PIXEL(inputImage, clamp(baseUV + vec2(rShift, 0.0), 0.0, 1.0)).r;
  float green = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0)).g;
  float blue = IMG_NORM_PIXEL(inputImage, clamp(baseUV - vec2(rShift, 0.0), 0.0, 1.0)).b;

  vec3 col = vec3(red, green, blue);
  float h = fract(hueShift);
  vec3 tint = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  col = mix(col, col * tint * 1.5, 0.25);

  gl_FragColor = vec4(col, 1.0);
}
