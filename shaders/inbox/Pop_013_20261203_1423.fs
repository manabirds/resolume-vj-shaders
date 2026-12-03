/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "starPoints", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 8.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

float starSDF(vec2 p, float pts, float innerRadius) {
    float a = atan(p.y, p.x);
    float b = 6.28318 / pts;
    float ann = mod(a, b) - b * 0.5;
    vec2 q = vec2(cos(ann), sin(ann)) * length(p);
    float d = length(q - vec2(innerRadius, 0.0));
    return d;
}

void main() {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    vec2 uv0 = uv;
    vec3 finalColor = vec3(0.0);
    
    float t = TIME * speed * 0.5;
    
    for (float i = 0.0; i < 3.0; i++) {
        uv = fract(uv * 1.5 - 0.5) - 0.5;
        
        float d = starSDF(uv, starPoints, 0.2 + 0.1 * sin(t + i));
        
        vec3 col = palette(length(uv0) + i * 0.3 + t * 0.2);
        
        d = sin(d * 8.0 + t) / 8.0;
        d = abs(d);
        d = pow(0.01 / d, 1.2);
        
        finalColor += col * d;
    }
    
    finalColor *= glowIntensity;
    finalColor = clamp(finalColor, 0.0, 1.0);
    
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}