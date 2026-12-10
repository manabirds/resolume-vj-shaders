/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "foldCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

    // Infinite polygonal tunnel transform
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Kaleidoscope fold
    float sector = 6.2831853 / foldCount;
    a = mod(a, sector) - sector * 0.5;
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    // Tunnel depth mapping with seamless loop
    float z = tunnelDepth / (r + 0.05) + t;
    z = mod(z, 10.0);
    
    vec2 st = p * z;
    float pattern = sin(st.x * 4.0 + t) * cos(st.y * 4.0 - t);
    
    vec3 col = vec3(0.0);
    float beam = smoothstep(0.0, 0.1, abs(pattern)) * (1.0 - r);
    
    vec3 baseCol = mix(primaryColor.rgb, palette(z * 0.1 + hueShift), 0.5);
    col = baseCol * beam * (glowIntensity + audioBass * 1.2);
    
    // Center core illumination
    float core = 0.05 / (r + 0.02 * beatPulse);
    col += primaryColor.rgb * core * (0.8 + audioMed);

    // Vignette & Seam Safety
    col *= smoothstep(1.0, 0.2, r);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
