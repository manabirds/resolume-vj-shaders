/*{
  "ISFVSN": "2.0",
  "TYPE": "filter",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    
    float r = length(p);
    float a = atan(p.y, p.x) + sin(ang) * 0.5;
    float tau = 6.2831853;
    float sector = tau / floor(sides);
    a = mod(a, sector);
    a = abs(a - sector * 0.5);
    
    vec2 kaleidoUV = r * vec2(cos(a), sin(a)) + 0.5;
    float split = rgbSplit * (1.0 + audioBass);
    
    float rChan = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV + vec2(split, 0.0), 0.0, 1.0)).r;
    float gChan = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV, 0.0, 1.0)).g;
    float bChan = IMG_NORM_PIXEL(inputImage, clamp(kaleidoUV - vec2(split, 0.0), 0.0, 1.0)).b;
    
    gl_FragColor = vec4(rChan, gChan, bChan, 1.0);
}
