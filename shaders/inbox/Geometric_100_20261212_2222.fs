/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = phase * 6.2831853;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float angleSegment = 6.2831853 / symmetry;
    a = mod(a, angleSegment) - angleSegment * 0.5;
    vec2 st = vec2(cos(a), sin(a)) * r;
    
    float z = 0.2 / (r + 0.05) + t * tunnelDepth * 0.5;
    z = mod(z, 10.0);
    
    float pattern = sin(st.x * 20.0 + z) * cos(st.y * 20.0 - z);
    pattern = abs(pattern);
    pattern = pow(0.05 / pattern, 1.2);
    
    vec3 baseCol = hsv2rgb(vec3(hueShift + z * 0.05 + audioMed * 0.2, 0.9, 1.0));
    vec3 col = baseCol * pattern;
    col += accentColor.rgb * smoothstep(0.4, 0.0, r) * (1.0 + audioBass);
    
    col *= glowIntensity;
    float centerMask = smoothstep(0.7, 0.1, r);
    col *= centerMask;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
