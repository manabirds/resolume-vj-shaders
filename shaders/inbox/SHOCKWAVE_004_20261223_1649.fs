/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Shockwave Overlay with chromatic dispersion", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phaseOffset = float(i) * 2.0;
            float waveRadius = fract((t - phaseOffset) * 0.25) * 1.5;
            float noise = sin(theta * 8.0 + t * 4.0) * uJaggedness;
            float dr = r - (waveRadius + noise);
            
            float intensity = smoothstep(0.08, 0.0, abs(dr)) * (1.0 - waveRadius / 1.5);
            intensity *= (1.0 + audioBoost * 2.0);
            
            vec3 waveCol = vec3(
                smoothstep(0.08, 0.0, abs(dr - uDispersion)),
                intensity,
                smoothstep(0.08, 0.0, abs(dr + uDispersion))
            );
            col += waveCol * intensity;
        }
    }
    
    col = smoothstep(0.02, 0.08, col);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
