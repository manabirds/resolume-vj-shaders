/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings driven by 3-band FFT audio reactivity.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["HARMONIC", "Overlay", "Audio"],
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
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProgress = mod(TIME * uSpeed * 0.125, 1.0);
    float t = loopProgress * 6.2831853;
    
    float bass = shapeAudio(uAudioLow);
    float mid = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 16; i++) {
        if (float(i) >= uStrings) continue;
        float fi = float(i);
        float yPos = (fi / uStrings - 0.5) * 0.8;
        
        float audioWeight = (fi < 5.0) ? bass : ((fi < 11.0) ? mid : high);
        float wave = sin(3.1415926 * uHarmonics * (uv.x + 0.5)) * sin(t * 3.0 + fi) * (uAmplitude + audioWeight * 0.08);
        
        float dist = abs(uv.y - (yPos + wave));
        float stringGlow = smoothstep(0.008, 0.001, dist);
        
        vec3 stringCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.2, 1.0), fi / uStrings);
        stringCol += vec3(1.0) * audioWeight;
        
        col += stringCol * stringGlow * 1.5;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
