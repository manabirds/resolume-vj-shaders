/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "warpZoom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
void main() {
  vec2 rawUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * glitchAmount;

  // Kaleidoscopic polar folding
  float r = length(uv) * warpZoom;
  float a = atan(uv.y, uv.x);
  float sector = 6.2831853 / kaleidoSlices;
  a = abs(mod(a + t * 0.2, sector) - 0.5 * sector);
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;

  // Scanline slice glitch sync with BPM
  float scanline = sin(kUV.y * 60.0 + t * 4.0);
  float glitchSlice = step(0.92, sin(kUV.y * 12.0 + TIME * 15.0 * glitchAmount)) * beat * 0.08;
  kUV.x += glitchSlice * sin(scanline * 10.0);

  // RGB Chromatic Aberration sampling
  float split = aberration * (1.0 + beat * 2.0 + audioBass * 0.5);
  vec2 uvR = clamp(kUV + vec2(split, 0.0), 0.0, 1.0);
  vec2 uvG = clamp(kUV, 0.0, 1.0);
  vec2 uvB = clamp(kUV - vec2(split, 0.0), 0.0, 1.0);

  float colR = IMG_NORM_PIXEL(inputImage, uvR).r;
  float colG = IMG_NORM_PIXEL(inputImage, uvG).g;
  float colB = IMG_NORM_PIXEL(inputImage, uvB).b;

  vec3 col = vec3(colR, colG, colB);
  if (hueShift > 0.01) {
    col = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.094, 4.188) + col.r * 2.0);
  }

  gl_FragColor = vec4(col, 1.0);
}
