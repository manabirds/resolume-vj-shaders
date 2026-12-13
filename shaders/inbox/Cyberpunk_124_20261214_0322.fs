/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }, { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] } ] }*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = 0.5 + 0.5 * cos(phase * 6.2831853);
    
    vec3 col = vec3(0.0);
    float d = length(uv);
    
    vec2 p = uv / (d + 0.001);
    float angle = atan(p.y, p.x);
    
    for(float i = 0.0; i < 4.0; i++) {
        float z = mod(i * 0.5 - t * 0.5, 2.0);
        float size = z * 1.5;
        float shape = abs(abs(p.x) + abs(p.y) - size);
        float intensity = smoothstep(0.05, 0.0, shape) / (z + 0.1);
        
        vec3 colMix = mix(primaryColor.rgb, secondaryColor.rgb, sin(i + t + hueShift * 6.28) * 0.5 + 0.5);
        col += colMix * intensity * (1.0 + beat * 0.5) * glowIntensity;
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
