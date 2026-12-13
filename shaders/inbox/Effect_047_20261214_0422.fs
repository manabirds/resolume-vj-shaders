/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "kaleidoSegments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "aberration", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "zoomAmount", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 centerUv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float audioBoost = audioBass * 0.3;
    
    float r = length(centerUv);
    float a = atan(centerUv.y, centerUv.x);
    
    float segs = max(2.0, floor(kaleidoSegments));
    float angleStep = 6.2831853 / segs;
    a = mod(a, angleStep);
    a = abs(a - angleStep * 0.5);
    
    float currentZoom = 1.0 + (zoomAmount + audioBoost) * (0.5 + 0.5 * sin(t)) + beat * 0.1;
    r *= currentZoom;
    
    vec2 mappedUv = vec2(cos(a), sin(a)) * r + 0.5 * (RENDERSIZE.xy / min(RENDERSIZE.x, RENDERSIZE.y));
    
    vec2 finalUv = mix(uv, mappedUv, 0.7);
    
    vec2 dir = finalUv - 0.5;
    float ab = aberration + audioBass * 0.02;
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(0.5 + dir * (1.0 + ab), 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(0.5 + dir, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(0.5 + dir * (1.0 - ab), 0.0, 1.0));
    
    vec3 col = vec3(colR.r, colG.g, colB.b);
    
    if (hueShift > 0.001) {
        vec3 hsv = rgb2hsv(col);
        hsv.x = fract(hsv.x + hueShift);
        col = hsv2rgb(hsv);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
