/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Audio-Reactive Kaleidoscopic Glitch & RGB Split FX",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "slices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "splitOffset", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioZoom", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
#define TWO_PI 6.28318530718

float hash1D(float p) {
  return fract(sin(p * 34.567) * 54321.123);
}

void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centered = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float t = mod(TIME * speed, 8.0) / 8.0 * TWO_PI;
  float bass = (audioBass + audioVolume * 0.5) * audioZoom;
  float beatHop = pow(0.5 + 0.5 * cos(phase * TWO_PI), 6.0) * 0.15;

  // Kaleidoscopic polar coordinate fold
  float r = length(centered);
  float a = atan(centered.y, centered.x) + sin(t * 0.5) * 0.3;
  float sector = TWO_PI / max(slices, 2.0);
  a = abs(mod(a, sector) - 0.5 * sector);
  vec2 foldedUV = vec2(cos(a), sin(a)) * r * (1.0 - bass * 0.3 - beatHop) + 0.5;

  // BPM synced scanline glitch slice
  float scanline = floor(gl_FragCoord.y * 0.05 + t * 4.0);
  float sliceJitter = (hash1D(scanline) - 0.5) * glitchAmount * 0.1 * step(0.65, hash1D(scanline * 1.7));
  foldedUV.x += sliceJitter;

  // Chromatic RGB split
  vec2 dir = normalize(centered + vec2(0.001));
  float shift = splitOffset * (1.0 + bass * 2.0);

  float cr = IMG_NORM_PIXEL(inputImage, clamp(foldedUV + dir * shift, 0.0, 1.0)).r;
  float cg = IMG_NORM_PIXEL(inputImage, clamp(foldedUV, 0.0, 1.0)).g;
  float cb = IMG_NORM_PIXEL(inputImage, clamp(foldedUV - dir * shift, 0.0, 1.0)).b;

  gl_FragColor = vec4(cr, cg, cb, 1.0);
}
