/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "scanScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    float t = TIME * speed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Rotating radar rings and HUD elements
    float col = 0.0;
    for(float i = 1.0; i <= 8.0; i++) {
        if(i > ringCount) break;
        float radius = 0.15 * i + 0.1;
        float ring = smoothstep(0.01, 0.002, abs(r - radius));
        float sweep = sin(a * 3.0 + t * (mod(i, 2.0) == 0.0 ? 2.0 : -2.0)) * 0.5 + 0.5;
        col += ring * sweep * (1.0 / i);
    }
    
    // Target lock crosshair
    float crossH = smoothstep(0.003, 0.001, abs(uv.y)) * step(r, 0.5) * step(0.1, r);
    float crossV = smoothstep(0.003, 0.001, abs(uv.x)) * step(r, 0.5) * step(0.1, r);
    col += (crossH + crossV) * 0.7;
    
    // Corner HUD brackets
    vec2 cuv = abs(uv);
    float bracket = step(0.4, max(cuv.x, cuv.y)) * step(max(cuv.x, cuv.y), 0.48);
    col += bracket * 0.5;
    
    col *= glowIntensity;
    
    vec3 baseColor = hsv2rgb(vec3(fract(hueShift + t * 0.05 + r * 0.2), 0.8, 1.0));
    vec3 finalColor = baseColor * col;
    
    float alpha = clamp(dot(finalColor, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}