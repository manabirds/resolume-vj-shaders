/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "specular", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
    p.y -= 0.15;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.2) return sqrt(dot(p - vec2(0.0, 1.2), p - vec2(0.0, 1.2))) - 0.1;
    vec2 p1 = p - vec2(-0.35, 0.35);
    vec2 p2 = p - vec2(0.35, 0.35);
    float r1 = length(p1) - 0.35;
    float r2 = length(p2) - 0.35;
    return min(r1, r2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float cT = cos(t);
    float sT = sin(t);
    
    vec3 col = vec3(0.02, 0.01, 0.05);
    
    for (float i = 0.0; i < 4.0; i++) {
        float id = i + 1.0;
        vec2 p = uv;
        float angle = t * 0.2 + id * 1.57;
        p *= mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        p.x += sin(t * 0.5 + id) * 0.4;
        p.y += cos(t * 0.3 + id) * 0.4;
        
        float d = sdHeart(p * (1.0 + id * 0.2));
        float mask = smoothStep(0.01, -0.01, d);
        
        vec3 baseCol = hsv2rgb(vec3(fract(hueShift + id * 0.25 + cT * 0.1), 0.8, 0.9));
        vec3 highlight = vec3(1.0) * smoothStep(0.1, -0.2, p.y + p.x * 0.5) * specular;
        
        col = mix(col, baseCol + highlight, mask * 0.8);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
