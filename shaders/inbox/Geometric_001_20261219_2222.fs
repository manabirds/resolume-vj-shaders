/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.2, 0.5, 0.7) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) * 0.785398;
    
    uv *= rot(t * 0.2);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segments = complexity;
    float an = 6.2831853 / segments;
    a = mod(a, an) - an * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    float d = length(p - vec2(0.3 + sin(t) * 0.05, 0.0));
    float pattern = smoothstep(0.04, 0.01, abs(d - (0.15 + pulse * 0.05)));
    
    float d2 = length(uv);
    float centerGlow = smoothstep(0.5, 0.0, d2);
    
    vec3 col = palette(r * 2.0 - t * 0.5) * pattern * glowIntensity;
    col += palette(d2 + t) * centerGlow * 0.4;
    
    float maxChannel = max(col.r, max(col.g, col.b));
    float alpha = clamp(maxChannel * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
