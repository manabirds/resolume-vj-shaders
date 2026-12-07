/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28318 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 base) {
    vec3 a = vec3(0.5);
    vec3 b = vec3(0.5);
    vec3 c = vec3(1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift / 6.28318;
    return base + 0.5 * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4 + phase * 6.28318;
    
    uv *= scale;
    uv *= rot(t * 0.1 * twist);
    
    vec2 p = uv;
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for (int i = 0; i < 4; i++) {
        p = uv + sin(p.yx * density + t + float(i)) * 0.5;
        float d = length(p);
        
        float wave = sin(d * 5.0 - t * 2.0 + audioBass * 2.0);
        accum += abs(1.0 / (wave * 3.0));
        
        vec3 colPart = palette(d * 0.5 + t * 0.2, primaryColor.rgb);
        col += colPart * (1.0 / (abs(wave) + 0.2)) * (0.5 + 0.5 * audioMed);
    }
    
    col *= 0.15 * glow;
    col += vec3(0.02, 0.05, 0.1);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}