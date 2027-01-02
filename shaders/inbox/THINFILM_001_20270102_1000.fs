/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Translucent thin-film ribbons drift effortlessly across pitch-black darkness, splitting light into shifting spectral bands through wavelength-specific optical path interference.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float bass = shapeAudio(audioBass) * uAudioGain;
    float high = shapeAudio(audioHigh) * uAudioGain;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 3; i++) {
        float fi = float(i);
        float yOffset = (fi - 1.0) * 0.28;
        float wave = sin(uv.x * 2.5 + t + fi * 1.57) * (0.15 + 0.05 * bass);
        wave += cos(uv.x * 6.0 - t * 1.3) * (0.04 + 0.02 * high);
        
        float dist = abs(uv.y - wave - yOffset);
        float ribbonWidth = 0.08 + 0.03 * sin(uv.x * 3.0 + t);
        
        if (dist < ribbonWidth) {
            float localNorm = dist / ribbonWidth;
            float opd = uFilmThickness * (1.0 - localNorm * localNorm) + 0.2 * sin(uv.x * 4.0);
            vec3 fringe = thinFilmSpectrum(opd);
            float edgeGlow = pow(1.0 - localNorm, 2.0);
            col += fringe * edgeGlow * (1.0 - dist / ribbonWidth);
        }
    }
    
    col *= uGlow;
    float edgeFade = smoothstep(0.9, 0.6, abs(uv.x));
    col *= edgeFade;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
