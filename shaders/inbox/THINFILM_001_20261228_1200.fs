/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Floating optical ribbons display shifting soap-bubble color spectra computed from precise wavelength path-difference formulas. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 thinFilmSpectrum(float pathDiff) {
    return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 4; i++) {
        float fi = float(i) - 1.5;
        float wave = sin(uv.x * (2.0 + fi * 0.5) + t + fi * 1.2) * 0.3;
        float d = abs(uv.y - wave - fi * 0.18);
        
        float pathDiff = uFilmThickness * (1.0 + 0.4 * sin(uv.x * 5.0 + t));
        vec3 spec = thinFilmSpectrum(pathDiff + fi * 0.3);
        
        float ribbon = 0.012 / (d + 0.003);
        col += spec * ribbon * uGlow;
    }
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
