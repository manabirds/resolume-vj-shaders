/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_EFFECT",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "splitOffset", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "sides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 }
  ]
}*/
void main() {
    vec2 st = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 uv = st - 0.5;
    uv.x *= RENDERSIZE.x / RENDERSIZE.y;

    float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
    float r = length(uv);
    float a = atan(uv.y, uv.x);

    float tau = 6.2831853 / sides;
    a = mod(a, tau);
    a = abs(a - tau * 0.5);
    vec2 kalUV = vec2(cos(a), sin(a)) * r + 0.5;
    
    float scanline = sin(st.y * 100.0 + t * 5.0) * glitchAmount * (audioBass + 0.2);
    kalUV.x += scanline;

    float off = splitOffset + audioBass * 0.02;
    float rChan = IMG_NORM_PIXEL(inputImage, clamp(kalUV + vec2(off, 0.0), 0.0, 1.0)).r;
    float gChan = IMG_NORM_PIXEL(inputImage, clamp(kalUV, 0.0, 1.0)).g;
    float bChan = IMG_NORM_PIXEL(inputImage, clamp(kalUV - vec2(off, 0.0), 0.0, 1.0)).b;

    gl_FragColor = vec4(rChan, gChan, bChan, 1.0);
}
