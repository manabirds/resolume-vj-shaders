/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Elegant horizontal bundle of razor-thin parallel platinum-white, ice-cyan, and sapphire silk filament threads.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.4 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopProgress = mod(TIME * uSpeed * 0.15, 1.0);
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    float audioMod = 1.0 + shapeAudio(uAudioMid) * 2.0 + shapeAudio(uAudioLow) * 1.5;
    
    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 7.5;
        float phaseOffset = fi * 0.15 * uPhaseSpread;
        float yWave = sin(uv.x * uTwist + t + phaseOffset) * uWaveAmp * audioMod;
        yWave += cos(uv.x * 0.5 - t * 0.5) * 0.05;
        
        float yTarget = fi * 0.025;
        float d = abs(uv.y - yTarget - yWave) - 0.002;
        float aa = max(fwidth(d), 1e-4);
        float mask = 1.0 - smoothstep(0.0, aa * 2.0, d);
        
        vec3 threadCol = mix(vec3(0.7, 0.9, 1.0), vec3(0.2, 0.5, 1.0), abs(fi)/7.5);
        col += threadCol * mask * uGlow;
    }
    
    float sideFade = smoothstep(0.8, 0.65, abs(uv.x));
    col *= sideFade;
    col = (1.0 - exp(-col * 1.3));
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
