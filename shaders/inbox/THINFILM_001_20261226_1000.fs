/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Translucent floating optical ribbons drift diagonally over pitch black while wavelength-dependent RGB path-difference calculations weave shimmering thin-film interference fringes. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 thinFilmSpectrum(float pathDiff) {
    return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioBass) * uAudioGain;

    float wave = sin(uv.x * 2.0 + t) * cos(uv.y * 2.0 - t);
    float pathDiff = (abs(uv.y - wave * 0.2) + uFilmThickness) * (1.0 + audioMod * 0.3);
    
    vec3 spectrum = thinFilmSpectrum(pathDiff);
    float ribbon = smoothstep(0.4, 0.0, abs(uv.y - wave * 0.2));
    
    vec3 col = spectrum * ribbon * uGlow;

    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        col *= smoothstep(0.02, 0.08, luma);
    }

    gl_FragColor = vec4(col, alpha);
}
