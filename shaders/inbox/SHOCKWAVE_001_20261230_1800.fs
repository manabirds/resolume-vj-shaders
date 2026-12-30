/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding concentric energy shockwaves carry chromatic dispersion spikes outward from a central explosive ignition point.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) continue;
        float phaseOffset = fract(t - float(i) * 0.25);
        float radius = phaseOffset * (0.8 + audioBoost * 0.5);
        float jagged = sin(a * 18.0 + float(i) * 3.0) * uJaggedness;
        float dist = abs(r - (radius + jagged));
        
        float intensity = smoothstep(0.04, 0.0, dist) / (phaseOffset + 0.2);
        
        // Chromatic dispersion offsets
        float rChan = smoothstep(0.04, 0.0, abs(r - (radius + jagged - uDispersion)));
        float bChan = smoothstep(0.04, 0.0, abs(r - (radius + jagged + uDispersion)));
        
        col += vec3(rChan, intensity, bChan) * (1.0 - phaseOffset);
    }
    
    col *= (1.2 + audioBoost * 2.0);
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
