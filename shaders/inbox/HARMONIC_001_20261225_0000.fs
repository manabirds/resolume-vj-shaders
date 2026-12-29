/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings reacting to 3-band FFT on pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float aHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yOffset = (fi - uStrings * 0.5) * 0.08;
        
        float audioMod = (fi < 5.0) ? (1.0 + aLow * 2.0) : ((fi < 11.0) ? (1.0 + aMid * 2.0) : (1.0 + aHigh * 2.0));
        float wave = sin(3.14159265 * uHarmonics * (uv.x + 0.5)) * sin(t + fi * 0.5) * uAmplitude * audioMod;
        
        float d = abs(uv.y - yOffset - wave);
        float fw = max(fwidth(d), 1e-4);
        float intensity = smoothstep(fw * 2.0, 0.0, d);
        intensity = pow(intensity, 0.8) / (d * 20.0 + 0.1);
        
        vec3 stringColor = mix(
            vec3(0.0, 1.0, 0.9),
            vec3(0.6, 0.1, 1.0),
            fi / max(uStrings, 1.0)
        );
        col += stringColor * intensity * 0.15;
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
