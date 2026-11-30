/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.0, "MIN": -3.14, "MAX": 3.14 } ] }*/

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
    
    // Rotate
    float cAngle = rotation + t * 0.1;
    mat2 rot = mat2(cos(cAngle), -sin(cAngle), sin(cAngle), cos(cAngle));
    uv *= rot;
    
    // Polar coordinates for kaleidoscope
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float numSectors = complexity;
    float angleStep = 6.28318 / numSectors;
    a = mod(a, angleStep) - angleStep * 0.5;
    
    vec2 q = vec2(cos(a), sin(a)) * r;
    
    // Tunnel effect
    float d_tunnel = 0.1 / (r + 0.05) + t;
    
    vec3 finalColor = vec3(0.0);
    
    for (float i = 1.0; i < 4.0; i++) {
        q = abs(q) - 0.2;
        q *= rot;
        
        float dist = length(q) * exp(-r);
        vec3 col = palette(dist + d_tunnel + i * 0.2);
        
        float pattern = sin(dist * 20.0 - t * 2.0);
        pattern = abs(pattern);
        pattern = pow(0.05 / pattern, 1.2);
        
        finalColor += col * pattern * (1.0 / (i * r + 0.5));
    }
    
    finalColor *= glowIntensity;
    
    // Vignette and background control
    finalColor *= smoothstep(1.5, 0.2, r);
    finalColor = clamp(finalColor, 0.0, 1.0);
    
    float alpha = dot(finalColor, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(finalColor, alpha);
}