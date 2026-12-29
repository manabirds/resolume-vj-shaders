/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Elegant horizontal bundle of razor-thin parallel platinum-white and ice-cyan silk threads.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.002, "MAX": 0.04 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 0.8 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float phase = fi * uPhaseSpread + t * uTwist;
        float yWave = sin(uv.x * uScale + phase) * uWaveAmp * (1.0 + audioMod);
        float dist = abs(uv.y - yWave);
        
        float intensity = uGlow / (dist + 0.001);
        vec3 threadCol = mix(vec3(0.6, 0.9, 1.0), vec3(1.0, 1.0, 1.0), abs(fi)/8.0);
        col += threadCol * intensity * 0.05;
    }
    
    col *= smoothstep(0.8, 0.6, abs(uv.x));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
