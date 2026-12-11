/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  // Polar kaleidoscope coordinate fold
  float r = length(uv) * (1.0 - zoomPulse * sin(t * 2.0) - audioBass * 0.2);
  float a = atan(uv.y, uv.x);
  float tau = 6.2831853;
  float sector = tau / floor(sides);
  a = mod(a, sector);
  a = abs(a - sector * 0.5);
  
  vec2 kUV = vec2(cos(a), sin(a)) * r + 0.5;
  
  // Chromatic Aberration Split
  vec2 shift = vec2(rgbSplit * (1.0 + audioMed), 0.0);
  float rCh = IMG_NORM_PIXEL(inputImage, clamp(kUV + shift, 0.0, 1.0)).r;
  float gCh = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0)).g;
  float bCh = IMG_NORM_PIXEL(inputImage, clamp(kUV - shift, 0.0, 1.0)).b;
  
  gl_FragColor = vec4(rCh, gCh, bCh, 1.0);
}
