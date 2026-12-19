/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "segments", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] } ] }*/
vec3 palette(float t) {
    vec3 a = vec3(0.5);
    vec3 b = vec3(0.5);
    vec3 c = vec3(1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float sa = 6.28318 / segments;
    a = mod(a, sa) - sa * 0.5;
    vec2 st = vec2(cos(a), sin(a)) * r;
    
    float z = fract(0.25 / max(r, 0.001) - t * 0.5);
    float pattern = sin(st.x * 20.0 + t * 4.0) * cos(st.y * 20.0 - t * 4.0);
    
    vec3 col = palette(z + t * 0.1) * abs(pattern) * (1.0 / (r + 0.1)) * glowIntensity;
    col += primaryColor.rgb * smoothstep(0.05, 0.0, abs(r - 0.5));
    
    col = col / (col + vec3(1.0));
    gl_FragColor = vec4(col, 1.0);
}
