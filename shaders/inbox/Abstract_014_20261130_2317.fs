/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed * 0.2;
    
    vec2 p = uv;
    float d = length(p);
    
    for(float i = 1.0; i < 5.0; i++) {
        p.x += sin(p.y + t + i) * 0.4 / i;
        p.y += cos(p.x - t + i) * 0.4 / i;
    }
    
    float angle = atan(p.y, p.x);
    float r = length(p);
    
    float pattern = sin(angle * complexity + r * 3.0 - t * 2.0);
    pattern = abs(pattern);
    pattern = pow(0.05 / pattern, 1.2);
    
    vec3 col = palette(r + t * 0.1 + pattern * 0.2);
    col *= pattern * glowIntensity;
    
    // Dark background and soft highlight compression
    col *= smoothstep(0.0, 0.2, r);
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}