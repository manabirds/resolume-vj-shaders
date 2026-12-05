/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 } ] }*/

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main(void) {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed * 0.5;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * twist;
    
    // Kaleidoscope mirror
    float n = 6.0;
    a = mod(a, 6.28318 / n) - 0.5 * (6.28318 / n);
    uv = r * vec2(cos(a), sin(a));
    
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for (float i = 0.0; i < 4.0; i++) {
        float ii = i / 4.0;
        vec2 p = uv;
        float z = fract(t * 0.2 + ii) * density;
        p *= z;
        
        float box = max(abs(p.x), abs(p.y)) - (1.0 + pulse * 0.2 * sin(t * 4.0));
        float d = abs(box);
        
        float intensity = smoothstep(0.05, 0.0, d) / (z * 0.5 + 0.1);
        vec3 baseCol = palette(ii + hueShift + t * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        col += baseCol * intensity * glow;
    }
    
    col += vec3(0.02, 0.05, 0.1) / (r + 0.1);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}