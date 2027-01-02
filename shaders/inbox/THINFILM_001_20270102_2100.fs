/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Silken optical thin-film interference ribbons ripple horizontally across the frame, splitting white light into shifting iridescent bands of chromatic separation.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapedFft(audioBass, TIME, 1.5) * uAudioGain;
    
    float wave = sin(uv.x * 4.0 + t * 2.0) * 0.3 + cos(uv.x * 2.0 - t) * 0.2;
    float dist = abs(uv.y - wave);
    
    float pathDiff = (dist * 5.0 + uFilmThickness) * (1.0 + bass * 0.3);
    vec3 spectrum = thinFilmSpectrum(pathDiff);
    
    float ribbonMask = smoothstep(0.4, 0.0, dist);
    vec3 col = spectrum * ribbonMask * uGlow * 3.0;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
