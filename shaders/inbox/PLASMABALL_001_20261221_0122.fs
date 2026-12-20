/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    float audioFactor = 1.0 + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 3.0;
    
    for (int i = 0; i < 10; i++) {
        if (float(i) < uArcCount) {
            float fi = float(i);
            float targetAngle = fi * (6.2831853 / uArcCount) + sin(t + fi) * 0.5;
            float angleDiff = abs(mod(theta - targetAngle + 3.14159, 6.2831853) - 3.14159);
            
            float noise = sin(r * 15.0 - t * 3.0 + fi * 2.0) * uTurbulence;
            float arc = 0.015 / (angleDiff + 0.01 + abs(noise) * 0.05);
            
            vec3 arcCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.1, 1.0), fract(fi * 0.3 + hueShift));
            if (mod(float(i), 2.0) == 0.0) arcCol = vec3(1.0);
            
            col += arcCol * arc * smoothstep(uRadius, 0.0, r) * audioFactor;
        }
    }
    
    col = smoothstep(0.02, 0.98, col);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
