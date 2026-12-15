/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic Mirror with Audio-Reactive Chromatic Glitch Filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "slices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopAngle = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.7 + 0.6 * audioBass);

  // Kaleidoscopic angle fold
  float a = atan(uv.y, uv.x) + loopAngle * 0.25;
  float r = length(uv) / (1.0 + beatPulse * zoomPulse);
  float sliceAngle = 6.2831853 / slices;
  a = abs(mod(a, sliceAngle) - sliceAngle * 0.5);
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;

  // Scanline jitter
  float scanline = sin(normUV.y * 120.0 + loopAngle * 4.0);
  float glitchStep = step(0.92, sin(normUV.y * 30.0 + phase * 6.2831853)) * glitchAmount * 0.04;
  kUV.x += glitchStep * scanline;

  // Chromatic RGB Aberration sampling
  float cShift = rgbSplit + beatPulse * 0.02;
  vec2 shiftDir = normalize(uv + vec2(0.001));

  vec2 uvR = clamp(kUV + shiftDir * cShift, 0.0, 1.0);
  vec2 uvG = clamp(kUV, 0.0, 1.0);
  vec2 uvB = clamp(kUV - shiftDir * cShift, 0.0, 1.0);

  float rCol = IMG_NORM_PIXEL(inputImage, uvR).r;
  float gCol = IMG_NORM_PIXEL(inputImage, uvG).g;
  float bCol = IMG_NORM_PIXEL(inputImage, uvB).b;

  vec3 col = vec3(rCol, gCol, bCol);
  
  if (hueShift > 0.01) {
    float lum = dot(col, vec3(0.299, 0.587, 0.114));
    col = mix(col, hsv2rgb(vec3(hueShift, 0.75, lum * 1.2)), 0.4);
  }

  gl_FragColor = vec4(col, 1.0);
}
