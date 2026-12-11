/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Audio-Reactive Kaleidoscopic RGB Split Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "splitOffset", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = normUV - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  if (kaleidoSlices > 1.5) {
    float r = length(p);
    float a = atan(p.y, p.x) + loopAngle * 0.25;
    float slice = 6.2831853 / kaleidoSlices;
    a = abs(mod(a, slice) - 0.5 * slice);
    p = vec2(cos(a), sin(a)) * r;
  }

  p /= (1.0 + beat * zoomWarp);
  p.x /= (RENDERSIZE.x / RENDERSIZE.y);
  vec2 uv = p + 0.5;

  float scanline = sin(uv.y * 120.0 + loopAngle * 4.0);
  float glitchStep = step(0.92, fract(sin(floor(uv.y * 30.0) + loopAngle * 2.0) * 43758.5453));
  float sliceShift = glitchStep * (scanline * 0.02 * glitchIntensity + beat * 0.015);

  float rShift = splitOffset * (1.0 + beat * 1.5) + sliceShift;
  float bShift = -splitOffset * (1.0 + beat * 1.5) - sliceShift;

  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(uv + vec2(rShift, 0.0), 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(uv + vec2(bShift, 0.0), 0.0, 1.0));

  vec3 col = vec3(cR.r, cG.g, cB.b);
  col += vec3(glitchStep * 0.15 * glitchIntensity);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
