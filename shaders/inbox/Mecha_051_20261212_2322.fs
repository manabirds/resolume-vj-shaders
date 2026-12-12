/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "complexity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.5, 8.0) * (2.5707963 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * corePulse;
    float audioBoost = 1.0 + audioBass * 0.5;
    
    vec2 uvRot = uv * rot(t * 0.5);
    float r = length(uv);
    float a = atan(uvRot.y, uvRot.x);
    
    float gear = smoothstep(0.3, 0.32, r) * (1.0 - smoothstep(0.48, 0.5, r));
    float teeth = sin(a * floor(complexity * 4.0) + t * 4.0);
    gear *= smoothstep(0.0, 0.1, teeth - 0.2);
    
    float core = smoothstep(0.25 + beat * 0.05, 0.0, r);
    float rings = sin(r * 30.0 - t * 8.0 + audioBass * 3.0);
    rings = smoothstep(0.8, 1.0, abs(rings));
    
    vec3 colBase = primaryColor.rgb;
    vec3 colShift = hsv2rgb(vec3(hueShift + t * 0.1, 0.8, 1.0));
    vec3 col = mix(colBase, colShift, 0.5);
    
    vec3 finalColor = vec3(0.0);
    finalColor += col * gear * 1.5;
    finalColor += vec3(1.0, 0.9, 0.7) * core * 2.0 * audioBoost;
    finalColor += colBase * rings * (0.5 + beat * 0.5);
    
    float rim = smoothstep(0.5, 0.0, abs(r - 0.4));
    finalColor += colShift * rim * glowIntensity;
    
    finalColor *= smoothstep(0.8, 0.2, r);
    
    gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), 1.0);
}
