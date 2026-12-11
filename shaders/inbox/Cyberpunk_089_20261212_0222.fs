/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.8, 1.0] } ] }*/
vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.xy);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec2 p = uv;
    p.x = abs(p.x);
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float z = mod(t * 1.5 + 1.0 / (r + 0.05), 4.0);
    float gate = smoothstep(0.0, 0.1, abs(fract(z * tunnelDensity) - 0.5) - 0.4);
    
    vec3 col = vec3(0.0);
    vec3 tint = palette(hueShift + z * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    
    float glowBeam = 0.05 / (abs(uv.y) + 0.02) * (0.5 + 0.5 * sin(t * 2.0 + r * 5.0));
    col += tint * gate * (2.0 + audioHigh * 2.0);
    col += neonColor.rgb * glowBeam * laserIntensity;
    
    float lasers = sin(a * 12.0 + t * 4.0) * 0.5 + 0.5;
    col += vec3(0.0, 0.8, 1.0) * pow(lasers, 4.0) * smoothstep(0.5, 0.1, r) * laserIntensity;
    
    col *= glow;
    col += vec3(audioBass * 0.2, 0.0, audioMed * 0.3);
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
