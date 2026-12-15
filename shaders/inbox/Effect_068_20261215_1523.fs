/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = uv - 0.5;
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(p);
    float a = atan(p.y, p.x);
    float segAngle = 6.2831853 / segments;
    a = mod(a, segAngle);
    a = abs(a - segAngle * 0.5);
    
    vec2 uvKaleido = vec2(cos(a), sin(a)) * r + 0.5;
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido + vec2(aberration, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvKaleido - vec2(aberration, 0.0), 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    gl_FragColor = finalCol;
}
