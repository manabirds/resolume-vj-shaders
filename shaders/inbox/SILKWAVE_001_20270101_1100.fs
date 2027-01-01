/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor-fine horizontal bundle of parallel platinum-white, ice-cyan, and sapphire silk filament threads glides smoothly across pure pitch blackness with crisp laminar grazing sheen.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.6 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    for(int i = 0; i < 14; i++) {
        float fi = float(i) - 7.0;
        float offset = fi * 0.035 * uPhaseSpread;
        float wave = sin(uv.x * 3.0 + t + offset) * uWaveAmp * (1.0 + shapeAudio(uAudioMid) * 1.5);
        float d = abs(uv.y - wave + offset * 0.2);
        
        float line = smoothstep(0.008, 0.001, d) * uGlow;
        vec3 threadCol = mix(vec3(0.7, 0.9, 1.0), vec3(0.1, 0.5, 1.0), abs(fi) / 7.0);
        col += threadCol * line;
    }
    
    col /= (1.0 + col);
    col = acesApprox(col);
    
    float edgeFade = smoothstep(0.8, 0.4, abs(uv.x));
    col *= edgeFade;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
