/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "split", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float seg = 6.2831853 / segments;
    a = mod(a, seg);
    a = abs(a - seg * 0.5);
    
    vec2 uvK = vec2(cos(a), sin(a)) * r * zoom + 0.5;
    
    vec2 sOffset = vec2(split * (1.0 + audioBass * 2.0), 0.0);
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvK + sOffset, 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvK, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvK - sOffset, 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
