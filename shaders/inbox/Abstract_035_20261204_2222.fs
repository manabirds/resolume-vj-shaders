/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": -3.0, "MAX": 3.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.263, 0.416, 0.557);
    return a + b * cos(6.28318 * (c * t + d + hueShift));
}

void main(void) {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * speed * 0.3;
    
    // Polar coordinates and twist
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a += twist * sin(r * density - t);
    
    vec2 p = vec2(cos(a), sin(a)) * r * scale;
    
    vec3 finalColor = vec3(0.0);
    
    for (float i = 0.0; i < 3.0; i++) {
        p = fract(p * 1.2) - 0.5;
        
        float d_wave = length(p) * exp(-length(uv));
        
        vec3 col = palette(length(uv) + i * 0.3 + t * 0.2);
        
        d_wave = sin(d_wave * density * 8.0 + t) / 8.0;
        d_wave = abs(d_wave);
        d_wave = pow(0.01 / d_wave, 1.2);
        
        finalColor += col * d_wave;
    }
    
    finalColor *= glow * (1.0 + 0.3 * sin(t * 2.0 + pulse));
    
    // Background check and safety
    finalColor = clamp(finalColor, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, 1.0);
}