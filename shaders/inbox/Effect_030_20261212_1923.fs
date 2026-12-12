/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = uv - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  // Kaleidoscopic angle folding
  float a = atan(p.y, p.x) + t * 0.25;
  float r = length(p);
  float sector = 6.2831853 / segments;
  a = abs(mod(a, sector) - sector * 0.5);
  vec2 foldedP = vec2(cos(a), sin(a)) * r;

  // Radial beat warp
  foldedP *= 1.0 - zoomWarp * beat * 0.35;
  foldedP.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 sampleUV = foldedP + 0.5;

  // Horizontal scanline glitch displacement
  float glitchLine = step(0.92, sin(sampleUV.y * 50.0 + t * 8.0));
  sampleUV.x += glitchLine * glitchIntensity * sin(t * 12.0) * 0.05;

  // RGB Chromatic Aberration sampling
  vec2 shift = normalize(sampleUV - 0.5 + 0.0001) * (rgbSplit * (1.0 + beat));
  float cr = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + shift, 0.0, 1.0)).r;
  float cg = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
  float cb = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - shift, 0.0, 1.0)).b;

  gl_FragColor = vec4(cr, cg, cb, 1.0);
}
