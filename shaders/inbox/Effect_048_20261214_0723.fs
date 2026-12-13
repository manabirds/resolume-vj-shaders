/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Club VJ Kaleidoscopic RGB-Split Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 baseUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centerUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float loop = mod(TIME * speed, 8.0) / 8.0;
  float t = loop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  // Audio-reactive zoom scale
  float zoom = 1.0 / (1.0 + beat * zoomPulse);
  centerUV *= zoom;
  
  // Kaleidoscopic mirror fold
  float r = length(centerUV);
  float a = atan(centerUV.y, centerUV.x) + sin(t) * 0.2;
  float slice = 6.2831853 / floor(kaleidoSlices);
  a = abs(mod(a, slice) - 0.5 * slice);
  vec2 foldedUV = vec2(cos(a), sin(a)) * r;
  
  // Re-map back to normalized 0..1 texture coordinates
  vec2 texUV = foldedUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  
  // BPM phase-synced scanline glitch slice
  float scanline = sin(baseUV.y * 80.0 + phase * 6.2831853);
  float glitchBlock = step(0.92, sin(baseUV.y * 12.0 + TIME * 8.0)) * glitchIntensity;
  float xShift = glitchBlock * (sin(TIME * 30.0) * 0.05 + beat * 0.02);
  texUV.x += xShift;
  
  // RGB Chromatic Aberration Split
  float split = rgbSplit * (1.0 + beat * 1.5);
  vec2 shiftR = vec2(split, 0.0);
  vec2 shiftB = vec2(-split, 0.0);
  
  float rCol = IMG_NORM_PIXEL(inputImage, clamp(texUV + shiftR, 0.0, 1.0)).r;
  float gCol = IMG_NORM_PIXEL(inputImage, clamp(texUV, 0.0, 1.0)).g;
  float bCol = IMG_NORM_PIXEL(inputImage, clamp(texUV + shiftB, 0.0, 1.0)).b;
  
  vec3 col = vec3(rCol, gCol, bCol);
  
  // Scanline overlay
  col -= scanline * 0.06 * glitchIntensity;
  
  // Hue rotation if needed
  if (hueShift > 0.01) {
    float angle = hueShift * 6.2831853;
    mat3 rotMat = mat3(
      0.299 + 0.701 * cos(angle) + 0.168 * sin(angle), 0.587 - 0.587 * cos(angle) + 0.330 * sin(angle), 0.114 - 0.114 * cos(angle) - 0.497 * sin(angle),
      0.299 - 0.299 * cos(angle) - 0.328 * sin(angle), 0.587 + 0.413 * cos(angle) + 0.035 * sin(angle), 0.114 - 0.114 * cos(angle) + 0.292 * sin(angle),
      0.299 - 0.300 * cos(angle) + 1.250 * sin(angle), 0.587 - 0.588 * cos(angle) - 1.050 * sin(angle), 0.114 + 0.886 * cos(angle) - 0.203 * sin(angle)
    );
    col = clamp(rotMat * col, 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, 1.0);
}
