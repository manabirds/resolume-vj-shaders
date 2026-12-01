/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 2.0, "MIN": -5.0, "MAX": 5.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.26, 0.41, 0.57) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.2;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    theta += twist * r - t;
    vec2 p = vec2(r * cos(theta), r * sin(theta));
    
    vec3 finalColor = vec3(0.0);
    float accum = 0.0;
    
    for (float i = 0.0; i < 3.0; i++) {
        p = fract(p * 1.2) - 0.5;
        
        float d = length(p) * exp(-length(uv));
        
        vec3 col = palette(length(uv) + i * 0.3 + t);
        
        d = sin(d * complexity + t) / 8.0;
        d = abs(d);
        d = pow(0.01 / d, 1.2);
        
        finalColor += col * d;
        accum += d;
    }
    
    finalColor *= glowIntensity * 0.4;
    finalColor = smoothstep(0.0, 1.0, finalColor);
    
    gl_FragColor = vec4(finalColor, 1.0);
}