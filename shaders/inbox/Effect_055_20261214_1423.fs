/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "kaleidoFolds", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "scanlineGlitch", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  
  float bass = (0.2 + 0.8 * audioBass) * pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0);
  float zoom = 1.0 - zoomPulse * (0.15 + 0.35 * bass) * sin(t * 2.0);
  uv *= zoom;
  
  if (kaleidoFolds >= 2.0) {
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float foldSector = 6.2831853 / kaleidoFolds;
    a = abs(mod(a, foldSector) - 0.5 * foldSector);
    uv = vec2(cos(a), sin(a)) * r;
  }
  
  vec2 sampleUV = uv * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  
  float glitchSlice = step(0.92, sin(sampleUV.y * 60.0 + t * 4.0));
  sampleUV.x += glitchSlice * scanlineGlitch * (0.05 * sin(t * 8.0) + audioHigh * 0.04);
  
  vec2 splitOffset = normalize(uv + vec2(0.0001)) * (rgbSplit + bass * 0.015);
  
  float rChan = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + splitOffset, 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(sampleUV - splitOffset, 0.0, 1.0)).b;
  
  vec3 col = vec3(rChan, gChan, bChan);
  
  float scanline = sin(normUV.y * RENDERSIZE.y * 1.5) * 0.05;
  col -= scanline;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
