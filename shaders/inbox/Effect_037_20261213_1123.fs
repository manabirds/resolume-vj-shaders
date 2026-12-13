/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "kaleidoSlices", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    p.x *= RENDERSIZE.x / RENDERSIZE.y;
    
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    // Kaleidoscopic angle folding
    float a = atan(p.y, p.x) + t * 0.2;
    float r = length(p);
    float slice = 6.2831853 / kaleidoSlices;
    a = abs(mod(a, slice) - slice * 0.5);
    vec2 kUV = vec2(cos(a), sin(a)) * r;
    
    // Audio-reactive dynamic zoom
    float zoom = 1.0 - zoomPulse * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) - 0.2 * audioBass;
    kUV *= zoom;
    kUV.x *= RENDERSIZE.y / RENDERSIZE.x;
    kUV += 0.5;
    
    // Glitch scanline displacement
    float scanMod = step(0.85, sin(kUV.y * 30.0 + t * 10.0)) * glitchIntensity * 0.02;
    kUV.x += scanMod;
    
    // RGB chromatic dispersion sampling
    float split = rgbSplit * (1.0 + 0.6 * audioHigh);
    vec2 dir = normalize(kUV - 0.5 + 0.0001);
    
    float colR = IMG_NORM_PIXEL(inputImage, clamp(kUV + dir * split, 0.0, 1.0)).r;
    float colG = IMG_NORM_PIXEL(inputImage, clamp(kUV, 0.0, 1.0)).g;
    float colB = IMG_NORM_PIXEL(inputImage, clamp(kUV - dir * split, 0.0, 1.0)).b;
    
    gl_FragColor = vec4(colR, colG, colB, 1.0);
}
