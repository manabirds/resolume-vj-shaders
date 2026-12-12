/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomWarp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float seg = floor(segments);
    a = mod(a, 6.2831853 / seg);
    a = abs(a - 3.1415926 / seg);
    
    vec2 kaleidoUV = vec2(cos(a), sin(a)) * r * (1.0 - zoomWarp * sin(t));
    kaleidoUV += 0.5;
    
    float split = rgbSplit * (1.0 + audioBass * glitchIntensity);
    float rCh = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV + vec2(split, 0.0), 0.0, 1.0)).r;
    float gCh = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV, 0.0, 1.0)).g;
    float bCh = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV - vec2(split, 0.0), 0.0, 1.0)).b;
    
    gl_FragColor = vec4(rCh, gCh, bCh, 1.0);
}
