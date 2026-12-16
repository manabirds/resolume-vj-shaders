/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "DESCRIPTION": "Club VJ Kaleido RGB Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);

  // Beat-reactive zoom
  uv *= 1.0 - beat * zoomPulse * 0.35;

  // Kaleidoscopic Angular Mirroring
  float slices = floor(kaleidoSlices);
  if (slices > 1.0) {
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float sector = 6.2831853 / slices;
    a = abs(mod(a + tLoop * 0.2, sector) - sector * 0.5);
    uv = vec2(cos(a), sin(a)) * r;
  }

  vec2 baseUV = uv * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;

  // BPM synced horizontal slice glitch
  float sliceBand = floor(baseUV.y * 22.0);
  float sliceDisplace = sin(sliceBand * 43.12 + tLoop * 8.0) * glitchAmount * 0.06;
  if (fract(sliceBand * 0.37 + tLoop) > 0.65) {
    baseUV.x += sliceDisplace * (1.0 + beat);
  }

  // Chromatic Aberration RGB split
  float split = rgbSplit * (1.0 + beat * 0.8);
  vec2 dir = normalize(uv + vec2(0.0001));
  vec2 rUV = baseUV + dir * split;
  vec2 gUV = baseUV;
  vec2 bUV = baseUV - dir * split;

  float rChan = IMG_NORM_PIXEL(inputImage, clamp(rUV, 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(gUV, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(bUV, 0.0, 1.0)).b;

  vec3 col = vec3(rChan, gChan, bChan);

  // Subtle scanline texture
  col *= 0.9 + 0.1 * sin(gl_FragCoord.y * 1.5);

  gl_FragColor = vec4(col, 1.0);
}
