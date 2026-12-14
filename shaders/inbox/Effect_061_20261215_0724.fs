/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "mixAmount", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 baseUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float seg = 6.2831853 / kaleidoSegments;
  a = mod(a, seg) - seg * 0.5;
  a = abs(a) + t * 0.1;
  
  vec2 kUV = vec2(cos(a), sin(a)) * (r * (1.0 - zoomWarp * beat));
  vec2 sampUV = kUV * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;
  
  float split = rgbSplit * (1.0 + 2.0 * audioBass);
  float rChan = IMG_NORM_PIXEL(inputImage, clamp(sampUV + vec2(split, 0.0), 0.0, 1.0)).r;
  float gChan = IMG_NORM_PIXEL(inputImage, clamp(sampUV, 0.0, 1.0)).g;
  float bChan = IMG_NORM_PIXEL(inputImage, clamp(sampUV - vec2(split, 0.0), 0.0, 1.0)).b;

  vec4 orig = IMG_NORM_PIXEL(inputImage, clamp(baseUV, 0.0, 1.0));
  vec3 proc = vec3(rChan, gChan, bChan);
  vec3 col = mix(orig.rgb, proc, mixAmount);

  gl_FragColor = vec4(col, 1.0);
}
