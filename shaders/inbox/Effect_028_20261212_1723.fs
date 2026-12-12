/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = normUV - 0.5;
  uv.x *= RENDERSIZE.x / RENDERSIZE.y;

  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + audioBass * 0.5);

  // Kaleidoscopic mirror folding
  if (kaleidoSlices > 1.0) {
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float sector = 6.2831853 / floor(kaleidoSlices);
    a = abs(mod(a + sin(t * 0.5) * 0.2, sector) - 0.5 * sector);
    uv = vec2(cos(a), sin(a)) * r;
  }

  // Audio radial zoom
  uv *= 1.0 - (zoomWarp * 0.3 + beat * 0.2);

  // Glitch scanline horizontal slice offset
  float slice = floor((uv.y + 0.5) * 24.0);
  float glitchSeed = sin(slice * 132.19 + floor(phase * 8.0) * 43.12);
  float glitchActive = step(1.0 - glitchAmount * 0.6, abs(glitchSeed));
  uv.x += glitchSeed * glitchActive * 0.06 * (0.4 + audioHigh);

  vec2 outUV = uv;
  outUV.x *= RENDERSIZE.y / RENDERSIZE.x;
  outUV += 0.5;

  vec2 splitOffset = vec2(chromaSplit * (1.0 + audioBass * 1.5), 0.0) * (1.0 + sin(t) * 0.3);
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(outUV + splitOffset, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(outUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(outUV - splitOffset, 0.0, 1.0));

  vec3 finalRGB = vec3(colR.r, colG.g, colB.b);

  if (hueShift > 0.01) {
    vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
    finalRGB = mix(finalRGB, finalRGB * hCol * 1.5, 0.4);
  }

  gl_FragColor = vec4(clamp(finalRGB, 0.0, 1.0), 1.0);
}
