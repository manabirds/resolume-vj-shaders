/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 }, { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    vec2 gridUV = uv * uGridScale;
    vec2 cellId = floor(gridUV);
    vec2 cellCoord = fract(gridUV) - 0.5;
    
    float audioDrive = 1.0 + 2.0 * shapeAudio(uAudioLow);
    float wave = sin(cellId.x * 0.2 + t) * cos(cellId.y * 0.2 - t) * uWaveFreq;
    float amp = clamp(0.5 + 0.5 * sin(wave + audioDrive), 0.0, 1.0);
    float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
    
    float dist = length(cellCoord);
    float dotMask = smoothstep(radius, radius - 0.05, dist);
    
    vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.1, 0.9), amp) * dotMask * (0.8 + 1.2 * amp);
    
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
