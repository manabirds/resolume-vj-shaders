/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "depth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "rotationRate", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    
    float numSectors = complexity;
    angle = mod(angle + t * rotationRate * 0.1, 6.28318 / numSectors);
    angle = abs(angle - 3.14159 / numSectors);
    
    vec2 p = vec2(cos(angle), sin(angle)) * radius;
    
    vec3 finalColor = vec3(0.0);
    float accum = 0.0;
    
    for(int i = 0; i < 4; i++) {
        p = fract(p * depth) - 0.5;
        
        float dist = length(p) * exp(-length(uv));
        
        vec3 col = palette(length(uv) + float(i)*0.2 + t*0.1);
        
        float beam = sin(dist * 20.0 - t * 2.0) / 20.0;
        beam = abs(beam);
        beam = 0.01 / (beam + 0.05);
        
        accum += beam;
        finalColor += col * beam;
    }
    
    finalColor *= (1.0 - length(uv) * 0.5);
    finalColor *= glowIntensity * 0.2;
    
    finalColor = clamp(finalColor, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, 1.0);
}