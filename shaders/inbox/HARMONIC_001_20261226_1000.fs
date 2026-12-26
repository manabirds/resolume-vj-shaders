/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings vibrate across a pure pitch-black background, responding dynamically to multi-band FFT frequency inputs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopP = mod(TIME * uSpeed * 0.25, 1.0);
    float t = loopP * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        float fi = float(i);
        if (fi >= uStrings) continue;
        
        float yOffset = (fi - uStrings * 0.5) * 0.07;
        float freqMult = 1.0 + fi * 0.3;
        
        float audioDrive = (fi < 5.0) ? uAudioLow : ((fi < 10.0) ? uAudioMid : uAudioHigh);
        float ampMod = uAmplitude * (1.0 + 2.5 * pow(clamp(audioDrive, 0.0, 1.0), 2.5));
        
        float wave = sin((uv.x + 0.8) * 3.14159265 * uHarmonics) * sin(t * freqMult) * ampMod;
        float dist = abs(uv.y - yOffset - wave);
        
        float filament = 0.0012 / max(dist, 0.0004);
        vec3 stringCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.6, 0.2, 1.0), fi / uStrings);
        col += stringCol * filament;
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
