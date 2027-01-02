/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Harmonic standing-wave strings stretch horizontally across the display, vibrating with multiple nodal peaks driven by simulated multi-band audio frequencies. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    float aMid = shapeAudio(uAudioMid);
    float aHigh = shapeAudio(uAudioHigh);
    
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yNorm = (fi - uStrings * 0.5) * (0.8 / max(uStrings, 1.0));
        float mode = 1.0 + mod(fi, uHarmonics);
        
        float audioMod = (fi < uStrings * 0.33) ? aLow : ((fi < uStrings * 0.66) ? aMid : aHigh);
        float localAmp = uAmplitude * (1.0 + 2.0 * audioMod);
        
        float wave = sin(PI * mode * (uv.x + 0.5)) * sin(t * 3.0 + fi) * localAmp;
        float d = abs(uv.y - yNorm - wave);
        
        float filament = 0.0015 / (d + 0.002);
        filament *= smoothstep(0.5, -0.5, abs(uv.x));
        
        vec3 tint = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.2, 1.0), fi / max(uStrings, 1.0));
        if (mod(fi, 3.0) == 0.0) tint = vec3(1.0);
        col += tint * filament * (0.8 + 0.5 * audioMod);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
