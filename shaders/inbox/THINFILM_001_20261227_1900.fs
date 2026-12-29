/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Floating optical ribbons shift through pearlescent soap-bubble spectra as mathematical path-difference equations calculate real-time structural color breakdown.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 thinFilmSpectrum(float pathDiff) {
    return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i) - 1.5;
        float waveY = uv.y + fi * 0.15 + sin(uv.x * 3.0 + t + fi) * (0.2 + bass * 0.1);
        float dist = abs(waveY);
        
        float pathDiff = uFilmThickness * (1.0 + dist * 4.0) + sin(uv.x * 10.0 - t * 2.0) * 0.2 * high;
        vec3 ribbonCol = thinFilmSpectrum(pathDiff);
        
        float line = smoothstep(0.08, 0.0, dist) * uGlow;
        col += ribbonCol * line;
    }
    
    col = clamp((1.0 - exp(-col * 1.3)), 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
