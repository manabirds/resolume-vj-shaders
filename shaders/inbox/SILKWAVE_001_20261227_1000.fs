/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A sleek horizontal bundle of razor-thin parallel silk filaments glides gracefully across pitch-black space in tightly braided harmonic transverse waves. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float yBase = fi * 0.03 * uScale;
        float wave = yBase + uWaveAmp * (1.0 + 0.5 * audioM) * sin(uv.x * uTwist + t + fi * uPhaseSpread);
        float dist = abs(uv.y - wave);
        
        float filament = smoothstep(0.005, 0.001, dist);
        vec3 threadCol = mix(vec3(0.9, 0.95, 1.0), vec3(0.2, 0.6, 1.0), fract(fi * 0.12));
        threadCol *= (1.0 + 1.2 * audioL);
        
        col += threadCol * filament * uGlow;
    }
    
    col *= smoothstep(0.8, 0.6, abs(uv.x));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
