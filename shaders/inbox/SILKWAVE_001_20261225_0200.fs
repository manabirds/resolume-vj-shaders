/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Horizontal bundle of razor-thin platinum-white and ice-cyan silk filament threads.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    for (int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float yOffset = fi * 0.035;
        float wave = sin(uv.x * uScale + t * uTwist + fi * uPhaseSpread) * uWaveAmp;
        float d = abs(uv.y - (yOffset + wave));
        float line = 0.0015 / (d + 0.0005);
        col += vec3(0.7, 0.95, 1.0) * line * uGlow * (0.8 + audioBoost * 0.5);
    }

    col /= (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
