/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An elegant horizontal bundle of razor-thin parallel platinum-white, ice-cyan, and sapphire silk filament threads flows in smooth harmonic undulations across a pure pitch-black background.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec3 col = vec3(0.0);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    for(int i = 0; i < 16; i++) {
        float fi = float(i) - 8.0;
        float yOffset = fi * 0.05 * uPhaseSpread;
        float wave = sin(uv.x * uScale + t * uTwist + fi * 0.4) * (uWaveAmp + 0.1 * audioMod);
        float dist = abs(uv.y - yOffset - wave);
        float intensity = uGlow * 0.005 / max(dist, 0.001);
        vec3 threadColor = vec3(0.8, 0.9, 1.0) * (0.5 + 0.5 * sin(fi + t));
        col += threadColor * intensity;
    }
    col = (1.0 - exp(-col * 1.3));
    col *= smoothstep(0.8, 0.3, abs(uv.x));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
