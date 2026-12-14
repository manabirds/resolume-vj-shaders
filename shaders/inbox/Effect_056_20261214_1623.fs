/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic Glitch & Spectrum Filter",
  "TYPE": "FF_EFFECT",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float tau = 6.2831853;
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * tau;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + t * 0.1;
  
  float n = floor(sides);
  a = mod(a, tau / n);
  a = abs(a - tau / (2.0 * n));
  
  vec2 mapUV = vec2(cos(a), sin(a)) * r + 0.5;
  mapUV = clamp(mapUV, 0.0, 1.0);
  
  // Audio reactive aberration
  float split = aberration * (1.0 + audioBass * 2.0);
  
  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(mapUV + vec2(split, 0.0), 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(mapUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(mapUV - vec2(split, 0.0), 0.0, 1.0));
  
  vec3 finalColor = vec3(colR.r, colG.g, colB.b);
  gl_FragColor = vec4(finalColor, 1.0);
}
