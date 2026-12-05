/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed * 0.5;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    a += twist * sin(r - t);
    
    vec2 p = vec2(r * cos(a), r * sin(a));
    vec3 col = vec3(0.0);
    
    for (float i = 1.0; i < 4.0; i++) {
        p = abs(p) / dot(p, p) - (0.8 + pulse * 0.1 * sin(t));
        float d_wave = length(p) * exp(-r);
        vec3 col_iter = palette(d_wave + i * 0.2 + t * 0.1);
        col += col_iter * (1.0 / (d_wave * density + 0.5));
    }
    
    col *= glow * 0.3;
    col = pow(col, vec3(0.8));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}