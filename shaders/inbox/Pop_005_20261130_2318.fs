/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "size", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p, float s) {
    p.y -= 0.2 * s;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0 * s)
        return length(p - vec2(0.25, 0.75) * s) - 0.25 * s;
    return sqrt(min(dot(p - vec2(0.0, 1.0) * s, p - vec2(0.0, 1.0) * s),
                    dot(p - vec2(0.5, 0.5) * s, p - vec2(0.5, 0.5) * s))) *
           (p.x - p.y > 0.0 ? 1.0 : -1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec3 col = vec3(0.0);
    float alpha = 0.0;
    
    for(float i = 0.0; i < 8.0; i++) {
        if(i >= density) break;
        float id = i + 1.0;
        float phase = t * (0.5 + 0.1 * id) + id * 1.5;
        float scale = size * (0.2 + 0.1 * sin(phase));
        
        vec2 pos = vec2(
            sin(id * 3.7 + t * 0.3) * 0.5,
            cos(id * 2.3 + t * 0.2) * 0.4
        );
        
        vec2 p = uv - pos;
        float d = sdHeart(p, scale);
        
        float glow = smoothstep(0.1, 0.0, abs(d)) * glowIntensity;
        float core = smoothstep(0.01, 0.0, d);
        
        float hue = fract(hueShift + id * 0.12 + t * 0.05);
        vec3 heartCol = hsv2rgb(vec3(hue, 0.8, 1.0));
        
        col += (heartCol * core + heartCol * 0.5 * glow);
        alpha = max(alpha, core + glow * 0.7);
    }
    
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}