/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "chromaSplit", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.0, "MAX": 0.05 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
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
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float angle = atan(p.y, p.x);
    float radius = length(p) / zoom;
    float segAngle = 6.2831853 / segments;
    angle = mod(angle, segAngle);
    angle = abs(angle - segAngle * 0.5);
    p = vec2(cos(angle), sin(angle)) * radius;
    vec2 centerUV = 0.5 + p * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy);
    float audioBoost = audioBass * 0.15;
    vec2 rUV = centerUV + vec2(chromaSplit + audioBoost, 0.0);
    vec2 gUV = centerUV;
    vec2 bUV = centerUV - vec2(chromaSplit + audioBoost, 0.0);
    float r = IMG_NORM_PIXEL(inputImage, clamp(rUV, 0.0, 1.0)).r;
    float g = IMG_NORM_PIXEL(inputImage, clamp(gUV, 0.0, 1.0)).g;
    float b = IMG_NORM_PIXEL(inputImage, clamp(bUV, 0.0, 1.0)).b;
    vec3 col = vec3(r, g, b);
    float scanline = sin(uv.y * RENDERSIZE.y * 1.5 + t * 4.0) * 0.08;
    col -= scanline;
    if (hueShift > 0.0) {
        vec3 hsv = rgb2hsv(col);
        hsv.x = fract(hsv.x + hueShift);
        col = hsv2rgb(hsv);
    }
    gl_FragColor = vec4(col, 1.0);
}
