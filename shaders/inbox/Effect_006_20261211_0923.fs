/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic mirror folding with audio-reactive RGB glitch filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "chromaOffset", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "glitchMix", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 rawUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = rawUV - 0.5;
  uv.x *= RENDERSIZE.x / RENDERSIZE.y;
  
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.6;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float seg = 6.2831853 / kaleidoSegments;
  a = abs(mod(a + t * 0.2, seg) - 0.5 * seg);
  
  vec2 kuv = vec2(cos(a), sin(a)) * r * (1.0 - zoomWarp * beat);
  kuv.x /= RENDERSIZE.x / RENDERSIZE.y;
  vec2 texUV = kuv + 0.5;
  
  float slice = step(0.92, sin(rawUV.y * 50.0 + t * 4.0)) * glitchMix * (0.02 + beat * 0.04);
  texUV.x += slice;
  
  float shift = chromaOffset * (1.0 + beat * 1.5);
  vec4 cR = IMG_NORM_PIXEL(inputImage, clamp(texUV + vec2(shift, 0.0), 0.0, 1.0));
  vec4 cG = IMG_NORM_PIXEL(inputImage, clamp(texUV, 0.0, 1.0));
  vec4 cB = IMG_NORM_PIXEL(inputImage, clamp(texUV - vec2(shift, 0.0), 0.0, 1.0));
  
  vec3 finalCol = vec3(cR.r, cG.g, cB.b);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
