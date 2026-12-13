/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaticSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 texCoord = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + 0.6 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float nSeg = max(kaleidoSlices, 2.0);
  float seg = 6.2831853 / nSeg;
  a = mod(a, seg) - 0.5 * seg;
  a = abs(a);

  float zoom = 1.0 - beat * zoomPulse * 0.35 + 0.1 * sin(t);
  vec2 kUv = vec2(cos(a), sin(a)) * r * zoom + 0.5;

  float scanline = sin(kUv.y * 120.0 + t * 10.0);
  float gShift = step(0.92, sin(kUv.y * 30.0 + t * 4.0)) * glitchAmount * (0.04 + 0.06 * audioHigh);
  kUv.x += gShift * scanline;

  vec2 shift = vec2(chromaticSplit * (1.0 + beat * 0.8), 0.0);
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(kUv + shift, 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(kUv, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(kUv - shift, 0.0, 1.0));

  vec3 col = vec3(cR.r, cG.g, cB.b);
  if (hueShift > 0.01) {
    col = 0.5 + 0.5 * cos(6.2831853 * (col + hueShift + t * 0.1));
  }

  gl_FragColor = vec4(col, 1.0);
}
