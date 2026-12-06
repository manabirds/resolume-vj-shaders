/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.3, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 } ] }*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed;
    
    // Twist effect
    float r = length(uv);
    float a = atan(uv.y, uv.x) + t * twist;
    uv = vec2(cos(a), sin(a)) * r;
    
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for(float i = 0.0; i < 4.0; i++) {
        uv = abs(uv) - (0.3 + 0.1 * pulse * sin(t + i));
        uv *= rot(0.5 + 0.1 * t);
        
        float d = length(uv) * exp(-length(uv));
        
        vec3 colBeat = palette(hueShift + i * 0.2 + t * 0.1, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
        
        d = sin(d * density + t * 2.0) / density;
        d = abs(d);
        d = pow(0.01 / d, 1.2);
        
        col += colBeat * d;
        accum += d;
    }
    
    col *= glow;
    col = clamp(col, 0.0, 1.0);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}