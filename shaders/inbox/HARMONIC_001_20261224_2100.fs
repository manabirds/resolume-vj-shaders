/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings 3-band FFT", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    int maxStr = int(uStrings + 0.5);
    for(int i=0; i<16; i++) {
        if(i >= maxStr) continue;
        float fi = float(i) / 16.0;
        float audioVal = (i < 5) ? pow(clamp(uAudioLow, 0.0, 1.0), 2.5) : ((i < 11) ? pow(clamp(uAudioMid, 0.0, 1.0), 2.5) : pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));
        float yPos = (fi - 0.5) * 1.2;
        float wave = sin(3.14159 * uHarmonics * uv.x + t) * (uAmplitude + audioVal * 0.1);
        float d = abs(uv.y - (yPos + wave));
        float line = smoothstep(0.015, 0.0, d);
        col += vec3(0.0, 0.8, 1.0) * line * (0.5 + fi * 0.5);
    }
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
