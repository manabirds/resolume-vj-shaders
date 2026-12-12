/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "zoomAmount", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 } ] }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUV = uv - 0.5;
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float bass = audioBass * 0.5;

    float r = length(centerUV);
    float a = atan(centerUV.y, centerUV.x);
    float seg = max(2.0, kaleidoSegments);
    a = mod(a, 6.2831853 / seg);
    a = abs(a - 3.14159 / seg);
    
    float zoom = 1.0 - (zoomAmount + bass) * (0.5 + 0.5 * sin(t));
    vec2 p = vec2(cos(a), sin(a)) * r * zoom;
    p += 0.5;

    float glitch = (step(0.95, sin(t * 10.0 + uv.y * 20.0)) * 0.05) * glitchIntensity;
    p.x += glitch;

    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(p + vec2(0.008 + audioHigh*0.01, 0.0), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(p, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(p - vec2(0.008 + audioHigh*0.01, 0.0), 0.0, 1.0));

    vec3 col = vec3(colR.r, colG.g, colB.b);
    
    if(hueShift > 0.01) {
        col = mix(col, col.gbr, hueShift);
    }

    gl_FragColor = vec4(col, 1.0);
}
