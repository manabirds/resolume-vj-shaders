/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 }, { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    
    uv *= uScale * (2.0 + pow(clamp(uAudioSub, 0.0, 1.0), 2.5) * 0.5);
    
    float n = uModeN + sin(t) * 1.5;
    float m = uModeM + cos(t) * 1.5;
    
    float x = uv.x;
    float y = uv.y;
    float f = cos(n * 3.14159265 * x) * cos(m * 3.14159265 * y) - cos(m * 3.14159265 * x) * cos(n * 3.14159265 * y);
    
    vec2 grad = vec2(
        -3.14159265 * n * sin(n * 3.14159265 * x) * cos(m * 3.14159265 * y) + 3.14159265 * m * sin(m * 3.14159265 * x) * cos(n * 3.14159265 * y),
        -3.14159265 * m * cos(n * 3.14159265 * x) * sin(m * 3.14159265 * y) + 3.14159265 * n * cos(m * 3.14159265 * x) * sin(n * 3.14159265 * y)
    );
    
    float lenGrad = max(length(grad), 0.0001);
    float dist = abs(f) / lenGrad;
    
    float intensity = smoothstep(uLineWidth, 0.0, dist);
    
    vec3 col = hsv2rgb(vec3(fract(hueShift + length(uv) * 0.2 + t * 0.05), 0.8, 1.0)) * intensity * (1.5 + audioBass * 2.0);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
