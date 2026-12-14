/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }
  ]
}*/
void main() {
  vec2 texUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float tau = 6.2831853;
  float segment = tau / max(sides, 1.0);
  a = mod(a, segment);
  a = abs(a - segment * 0.5);
  
  vec2 kUV = vec2(cos(a), sin(a)) * r;
  kUV *= (1.0 - zoomWarp * audioBass);
  kUV += 0.5;
  
  float shift = aberration * (1.0 + audioHigh * 2.0);
  float red = IMG_NORM_PIXEL(inputImage, clamp(kUV + vec2(shift, 0.0), 0.0, 1.0)).r;
  float green = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0)).g;
  float blue = IMG_NORM_PIXEL(inputImage, clamp(kUV - vec2(shift, 0.0), 0.0, 1.0)).b;
  
  gl_FragColor = vec4(red, green, blue, 1.0);
}
