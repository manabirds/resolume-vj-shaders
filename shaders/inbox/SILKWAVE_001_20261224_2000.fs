/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Elegant horizontal platinum silk filament threads flowing across background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 0.5 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * uSpeed, 8.0) / 8.0;
    float phase = tLoop * 6.2831853;
    float acc = 0.0;
    for (int i = 0; i < 12; i++) {
        float fi = float(i) * 0.3;
        float yWave = sin(uv.x * uTwist + phase + fi * uPhaseSpread) * uWaveAmp;
        float d = abs(uv.y - yWave);
        acc += smoothstep(0.02, 0.0, d);
    }
    float edgeFade = smoothstep(0.8, 0.5, abs(uv.x));
    float audioMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.8, 0.9, 1.0) * acc * 0.25 * uGlow * edgeFade;
    col += vec3(0.0, 0.6, 1.0) * acc * 0.1 * (1.0 + audioMid * 2.0) * edgeFade;
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
