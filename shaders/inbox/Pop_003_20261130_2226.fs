/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.0, "MIN": -3.14, "MAX": 3.14 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdistHeart(vec2 p) {
    p.y -= max(abs(p.x) * 0.7, 0.0);
    vec2 q = abs(p);
    return length(q - vec2(0.25, 0.25)) - 0.35;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed * 0.5;
    vec3 col = vec3(0.0);
    float alpha = 0.0;
    
    for(float i = 0.0; i < 6.0; i++) {
        float id = i + 1.0;
        vec2 p = uv;
        p.y += mod(t * (0.2 + id * 0.1), 3.0) - 1.5;
        p.x += sin(t * 0.5 + id) * 0.4;
        
        float d = sdistHeart(p);
        float glow = 0.02 / (abs(d) + 0.02);
        
        vec3 baseCol = hsv2rgb(vec3(fract(hueShift + id * 0.15 + t * 0.05), 0.8, 1.0));
        col += baseCol * glow * glowIntensity * smoothstep(0.5, -0.5, d);
        alpha = max(alpha, smoothstep(0.1, 0.0, d));
    }
    
    gl_FragColor = vec4(col, alpha);
}