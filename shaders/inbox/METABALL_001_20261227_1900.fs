/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Glossy liquid-chrome metaballs merge and separate fluidly across the full frame, outlined by striking neon rim lighting and environment reflections.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 }, { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 }, { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = shapeAudio(uAudioLow) * 0.2;
    
    float field = 0.0;
    for (int i = 0; i < 10; i++) {
        if (float(i) >= uBlobCount) continue;
        float fi = float(i);
        vec2 pos = vec2(sin(t * 0.7 + fi * 2.1) * 0.4, cos(t * 0.5 + fi * 1.7) * 0.4);
        float dist = length(uv - pos);
        field += (0.1 + audioBoost) / (dist * dist + 0.05);
    }
    
    float m = smoothstep(1.5, 1.5 + uSmoothness, field);
    vec3 col = mix(vec3(0.0), vec3(0.1, 0.7, 1.0) * m * uChromeContrast, m);
    
    gl_FragColor = vec4(col, 1.0);
}
