/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0},
    {"NAME": "zoom", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5},
    {"NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0]}
  ]
}*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 base) {
    vec3 a = vec3(0.5);
    vec3 b = vec3(0.5);
    vec3 c = vec3(1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.2831853 * (c * t + d + base));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.x);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float segment = 6.2831853 / symmetry;
    a = mod(a, segment) - segment * 0.5;
    vec2 st = vec2(cos(a), sin(a)) * r;
    
    float tunnel = fract(1.0 / (r + 0.05) - t * 0.5);
    st *= rot(t + 1.0 / (r + 0.1));
    
    float pattern = abs(sin(st.x * zoom * 10.0) * cos(st.y * zoom * 10.0));
    pattern = smoothstep(0.4, 0.5, pattern);
    
    float core = smoothstep(0.4, 0.0, r);
    float rings = sin(r * 30.0 - t * 4.0 + audioBass * 2.0);
    rings = smoothstep(0.8, 1.0, abs(rings));
    
    vec3 col = palette(r * 2.0 - t * 0.2, primaryColor.rgb);
    float intensity = (pattern * 0.8 + rings * 1.2 + core * 2.0);
    intensity *= smoothstep(0.8, 0.1, r);
    
    col *= intensity * glowIntensity;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
