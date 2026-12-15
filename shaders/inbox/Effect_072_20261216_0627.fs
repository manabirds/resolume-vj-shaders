/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "DESCRIPTION": "Kaleido Mirror and RGB Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float cycle = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = cycle * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.5 * audioBass);

  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float slice = 6.2831853 / floor(kaleidoSlices);
  a = abs(mod(a + loopTheta * 0.25, slice) - 0.5 * slice);
  vec2 kUv = vec2(cos(a), sin(a)) * r + 0.5;

  float sliceY = floor(kUv.y * 24.0);
  float sliceJitter = sin(sliceY * 13.37 + loopTheta * 4.0) * glitchAmount * (0.02 + beat * 0.05);
  kUv.x += sliceJitter;

  float split = rgbSplit * (1.0 + beat * 1.5);
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(kUv + vec2(split, 0.0), 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(kUv, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(kUv - vec2(split, 0.0), 0.0, 1.0));

  vec3 finalCol = vec3(colR.r, colG.g, colB.b);
  float scanline = 0.95 + 0.05 * sin(texUV.y * 300.0);
  finalCol *= scanline * glowIntensity;

  finalCol = hsv2rgb(vec3(fract(hueShift + 0.1), 0.7, 1.0)) * finalCol.r * 0.2 + finalCol * 0.85;
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
