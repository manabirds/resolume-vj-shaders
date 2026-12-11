/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "zoomFactor", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    p.x *= RENDERSIZE.x / RENDERSIZE.y;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float angle = atan(p.y, p.x);
    float radius = length(p) / zoomFactor;
    
    float seg = max(2.0, floor(kaleidoSegments));
    float aSeg = 6.2831853 / seg;
    angle = mod(angle, aSeg);
    angle = abs(angle - aSeg * 0.5);
    
    vec2 kp = vec2(cos(angle), sin(angle)) * radius;
    kp.x *= RENDERSIZE.y / RENDERSIZE.x;
    kp += 0.5;
    
    float scanline = step(0.5, fract(uv.y * 100.0 + t * 4.0)) * 0.1 * glitchAmount;
    kp.x += scanline * (audioBass - 0.5);
    
    float cOffset = chromaSplit * (1.0 + audioMed * 2.0);
    vec2 uvR = kp + vec2(cOffset, 0.0);
    vec2 uvG = kp;
    vec2 uvB = kp - vec2(cOffset, 0.0);
    
    float r = IMG_NORM_PIXEL(inputImage, clamp(uvR, 0.0, 1.0)).r;
    float g = IMG_NORM_PIXEL(inputImage, clamp(uvG, 0.0, 1.0)).g;
    float b = IMG_NORM_PIXEL(inputImage, clamp(uvB, 0.0, 1.0)).b;
    
    vec3 col = vec3(r, g, b);
    col += scanline;
    
    gl_FragColor = vec4(col, 1.0);
}
