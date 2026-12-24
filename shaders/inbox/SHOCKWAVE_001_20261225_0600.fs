/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-blast concentric energy shockwaves with chromatic dispersion.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopProgress = mod(TIME * uSpeed * 0.25, 8.0) / 8.0;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) continue;
        float offset = float(i) * 0.33;
        float phase = fract(loopProgress + offset);
        float targetR = phase * 0.75;
        
        float noiseMod = sin(theta * 12.0 + loopProgress * 6.0) * uJaggedness;
        float currentR = targetR + noiseMod;
        
        float distR = abs(r - currentR);
        float ringWidth = 0.015 + audioBoost * 0.02;
        
        if (distR < ringWidth) {
            float intensity = (1.0 - phase) * (1.0 - distR / ringWidth) * (1.5 + audioBoost * 3.0);
            
            float rChan = smoothstep(ringWidth, 0.0, abs(r - (currentR - uDispersion)));
            float gChan = smoothstep(ringWidth, 0.0, distR);
            float bChan = smoothstep(ringWidth, 0.0, abs(r - (currentR + uDispersion)));
            
            col += vec3(rChan, gChan, bChan) * intensity * vec3(0.0, 1.0, 1.0);
        }
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(luma * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
