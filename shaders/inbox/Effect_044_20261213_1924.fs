/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaOffset", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash1(float n) {
  return fract(sin(n) * 43758.5453123);
}

void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 p = normUV - 0.5;
  p.x *= RENDERSIZE.x / RENDERSIZE.y;

  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float beatKick = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * zoomWarp + audioBass * 0.3;

  // Kaleidoscopic angle mirror folding
  float r = length(p);
  float a = atan(p.y, p.x);
  float slice = 6.2831853 / kaleidoSlices;
  a = abs(mod(a + sin(tLoop) * 0.3, slice) - slice * 0.5);

  // Audio-reactive zoom & warp
  r = pow(r, 1.0 - beatKick * 0.4);
  vec2 foldedP = vec2(cos(a), sin(a)) * r;
  foldedP.x *= RENDERSIZE.y / RENDERSIZE.x;
  vec2 uv = foldedP + 0.5;

  // BPM synced scanline glitch displacement
  float scanline = floor(normUV.y * 40.0);
  float glitchTrigger = step(0.85, hash1(scanline + floor(TIME * 4.0))) * glitchIntensity;
  float shiftX = (hash1(scanline + tLoop) - 0.5) * 0.08 * glitchTrigger;
  uv.x += shiftX;

  // High-impact Chromatic Aberration RGB split
  vec2 redOffset = vec2(chromaOffset * (1.0 + beatKick * 2.0), 0.0);
  vec2 blueOffset = -redOffset;

  float rChan = IMG_NORM_PIXEL(inputImage, clamp(uv + redOffset, 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(uv, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(uv + blueOffset, 0.0, 1.0)).b;

  vec3 finalCol = vec3(rChan, gChan, bChan);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
