/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 } ] }*/

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= scale;
    
    float t = TIME * speed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a += twist * sin(t * 0.5 + r * 2.0);
    
    vec2 p = vec2(cos(a), sin(a)) * r;
    
    vec3 col = vec3(0.0);
    
    for(float i = 0.0; i < 4.0; i++) {
        float z = fract(t * 0.2 + i * 0.25);
        float size = mix(3.0, 0.1, z);
        float d = abs(max(abs(p.x), abs(p.y)) - size);
        
        float pPulse = 1.0 + pulse * 0.2 * sin(t * 5.0 - z * 10.0);
        d /= pPulse;
        
        float intensity = smoothstep(0.08, 0.01, d) / (z * z * 4.0 + 0.2);
        
        vec3 baseCol = palette(z + hueShift + i * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        col += baseCol * intensity * glow;
    }
    
    col += vec3(0.05, 0.1, 0.2) / (r + 0.2);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}