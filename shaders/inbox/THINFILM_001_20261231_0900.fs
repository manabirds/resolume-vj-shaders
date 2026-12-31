/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Delicate optical thin-film ribbons drift sparsely across wide black breakdown space, evaluating wavelength-specific path-difference reflections as their local surface angles slowly undulate. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioEnv = pow(clamp(uAudioGain, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for(int i = 0; i < 3; i++) {
        float fi = float(i) - 1.0;
        float ribbonY = uv.y - (fi * 0.25 + 0.1 * sin(uv.x * 2.0 + t + fi));
        float thickness = uFilmThickness * (1.0 + 0.2 * audioEnv * tCircle.x);
        float pathDiff = abs(ribbonY) * 10.0 * thickness + fi * 0.5 + tCircle.y;
        vec3 spectrum = 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
        float envelope = smoothstep(0.18, 0.0, abs(ribbonY)) * uGlow;
        col += spectrum * envelope;
    }
    col *= smoothstep(0.8, 0.2, abs(uv.x));
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, lum), alpha);
}
