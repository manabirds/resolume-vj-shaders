/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Synchronized laser arrays fan upward from the bottom floor boundary, casting wide fan-shaped beams into the upper dark expanse.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed * 0.1, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 pos = vec2(abs(uv.x), uv.y + 0.5);
    float angle = atan(pos.x, pos.y);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 8; i++) {
        if (float(i) * 2.0 < uEmitterCount) {
            float offset = (float(i) - 2.0) * 0.15;
            float sweep = sin(t + float(i)) * uFanSpread;
            float beam = abs(angle - sweep - offset);
            float intensity = smoothstep(0.05, 0.0, beam) / (pos.y + 0.2);
            col += vec3(0.0, 1.0, 0.8) * intensity * (1.0 + audioBoost * 2.0);
        }
    }
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
