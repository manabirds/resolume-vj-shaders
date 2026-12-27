/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Tensioned horizontal strings span across pitch-black space, oscillating in crisp standing-wave harmonics driven independently by low, mid, and high frequency bands. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i) - 7.5;
        float yBase = fi * 0.06;
        
        float bandFactor = (i < 5) ? (1.0 + 2.0 * audioL) : ((i < 11) ? (1.0 + 2.0 * audioM) : (1.0 + 2.0 * audioH));
        float wave = sin(3.14159 * uHarmonics * (uv.x + 0.5)) * sin(t * 3.0 + fi) * uAmplitude * bandFactor;
        
        float dist = abs(uv.y - (yBase + wave));
        float filament = smoothstep(0.008, 0.001, dist);
        
        vec3 stringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.1, 0.9), (fi + 7.5) / 15.0);
        col += stringCol * filament;
    }
    
    col *= smoothstep(0.8, 0.6, abs(uv.x));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
