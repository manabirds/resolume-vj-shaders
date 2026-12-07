/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5 + phase * 6.2831853;
    float bass = 0.5 + 0.5 * audioBass;
    
    vec3 col = vec3(0.0);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float numGates = density;
    float z = fract(r * numGates - t);
    float id = floor(r * numGates - t);
    
    if (r > 0.05) {
        float d = abs(mod(a + t * 0.2, 3.14159 / 3.0) - 3.14159 / 6.0);
        float gate = smoothstep(0.1, 0.0, abs(z - 0.5) - 0.1);
        float edge = smoothstep(0.05, 0.0, abs(d - 0.5));
        
        float intensity = gate * (1.0 + bass * pulse) * glowIntensity;
        vec3 baseCol = mix(primaryColor.rgb, vec3(1.0, 0.0, 0.5), sin(id + hueShift * 6.28) * 0.5 + 0.5);
        col += baseCol * intensity / (z + 0.1);
    }
    
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}