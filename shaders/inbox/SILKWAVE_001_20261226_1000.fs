/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A sleek horizontal bundle of razor-thin parallel platinum-white, ice-cyan, and sapphire silk filament threads vibrates gently across a pure pitch-black stage void. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.05, "MAX": 0.5 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = TIME * uSpeed * 2.0 + phase * 6.2831853;
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float midBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        float fi = float(i) - 6.0;
        float waveY = sin(uv.x * uTwist + t + fi * uPhaseSpread) * uWaveAmp * (1.0 + bassBoost);
        float dist = abs(uv.y - waveY - fi * 0.03);
        float filament = smoothstep(0.015, 0.001, dist);
        
        vec3 threadCol = mix(vec3(0.1, 0.6, 0.95), vec3(0.9, 0.95, 1.0), float(i) / 12.0);
        col += threadCol * filament * (0.6 + 0.4 * sin(t + fi));
    }
    
    col *= (1.0 + 1.5 * midBoost) * uGlow;
    col *= smoothstep(1.5, 0.8, abs(uv.x));
    col = (1.0 - exp(-col * 1.3));
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, l);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
