/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaticSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "bassZoomWarp", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sliceGlitch", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mixAmount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 19.19;
  return fract(p * p);
}

void main() {
  vec2 rawUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

  // 1. Audio-reactive radial scale zoom
  float zoom = 1.0 - (bassZoomWarp * 0.25 * beat);
  vec2 p = centerUV * zoom;

  // 2. Kaleidoscopic angular folding
  float r = length(p);
  float a = atan(p.y, p.x);
  float seg = 6.2831853 / kaleidoSegments;
  a = mod(a + tCycle * 0.15, seg) - 0.5 * seg;
  a = abs(a);
  vec2 foldedUV = vec2(cos(a), sin(a)) * r;

  // Convert back to 0..1 normalized texture coordinates
  vec2 texUV = foldedUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;

  // 3. Glitch horizontal slice displacement
  float sliceId = floor(texUV.y * 22.0);
  float rnd = hash11(sliceId + floor(tLoop * 14.0));
  float glitchX = step(0.7, rnd) * (rnd - 0.5) * 0.12 * sliceGlitch * (1.0 + beat);
  texUV.x += glitchX;

  // 4. Chromatic aberration sampling
  vec2 splitOffset = normalize(centerUV + 0.0001) * chromaticSplit * (1.0 + beat * 1.5);
  float redCh   = IMG_NORM_PIXEL(inputImage, clamp(texUV + splitOffset, 0.0, 1.0)).r;
  float greenCh = IMG_NORM_PIXEL(inputImage, clamp(texUV, 0.0, 1.0)).g;
  float blueCh  = IMG_NORM_PIXEL(inputImage, clamp(texUV - splitOffset, 0.0, 1.0)).b;

  vec4 processed = vec4(redCh, greenCh, blueCh, 1.0);
  vec4 original = IMG_NORM_PIXEL(inputImage, rawUV);

  gl_FragColor = mix(original, processed, mixAmount);
}
