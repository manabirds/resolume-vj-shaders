/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.0, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.26, 0.41, 0.57) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale;
    
    float t = TIME * speed * 0.2;
    
    // Kaleidoscope symmetry
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    
    float segments = complexity;
    angle = mod(angle, 6.28318 / segments) - (3.14159 / segments);
    uv = radius * vec2(cos(angle), sin(angle));
    
    // Tunnel effect
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for (int i = 0; i < 4; i++) {
        uv = abs(uv) / dot(uv, uv) - 0.7;
        uv *= mat2(cos(twist + t), -sin(twist + t), sin(twist + t), cos(twist + t));
        
        float d = length(uv) * exp(-length(uv));
        vec3 color = palette(length(uv) + t + float(i)*0.2);
        
        d = sin(d * 8.0 + t * pulse) / 8.0;
        d = abs(d);
        d = pow(0.01 / d, 1.2);
        
        accum += d;
        col += color * d;
    }
    
    col = col / (accum + 0.1) * glow;
    col = clamp(col, 0.0, 1.0);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}