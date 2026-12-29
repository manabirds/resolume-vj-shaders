/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Horizontal bundle of ultra-thin platinum-white and ice-cyan silk threads.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.05, "MAX": 0.6 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMidP = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float audioLowP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float accum = 0.0;
    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float phaseOffset = fi * uPhaseSpread;
        float waveY = sin(uv.x * uScale * uTwist + t + phaseOffset) * uWaveAmp * (1.0 + audioMidP);
        waveY += cos(uv.x * 2.0 - t * 0.5) * 0.1;
        float dist = abs(uv.y - (fi * 0.03 + waveY));
        accum += (1.0 - smoothstep(0.001, 0.008, dist)) / (1.0 + abs(fi) * 0.3);
    }
    
    float hFade = smoothstep(0.8, 0.5, abs(uv.x));
    accum *= hFade * uGlow;
    
    vec3 col = vec3(0.7, 0.9, 1.0) * accum + vec3(0.2, 0.5, 1.0) * accum * 0.5;
    col = (1.0 - exp(-col * 1.3));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
