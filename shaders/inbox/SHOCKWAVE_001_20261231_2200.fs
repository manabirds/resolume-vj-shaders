/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric energy blast waves shatter outward with sharp RGB chromatic aberration spikes along their edges.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 }, { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) < uWaves) {
            float phaseOffset = float(i) * 0.25;
            float waveRadius = fract(t + phaseOffset) * 1.5;
            float noiseMod = sin(theta * 12.0 + t * 6.0) * uJaggedness;
            float currentR = r + noiseMod;
            
            float distR = abs(currentR - waveRadius);
            float ringR = smoothstep(0.06, 0.0, distR) * (1.0 - waveRadius / 1.5);
            
            float distG = abs((currentR + uDispersion) - waveRadius);
            float ringG = smoothstep(0.06, 0.0, distG) * (1.0 - waveRadius / 1.5);
            
            float distB = abs((currentR + uDispersion * 2.0) - waveRadius);
            float ringB = smoothstep(0.06, 0.0, distB) * (1.0 - waveRadius / 1.5);
            
            col += vec3(ringR, ringG, ringB) * (1.0 + audioKick * 2.0);
        }
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
