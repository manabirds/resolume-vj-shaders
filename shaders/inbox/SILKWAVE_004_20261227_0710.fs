/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Platinum-white and ice-cyan harmonic silk filament bundle with bilateral stepped geometric arch framing and edge-sweep pulses [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.05, "MAX": 1.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.3);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float drive = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));

    float edge = 0.72;
    float horizFade = smoothstep(edge, edge - 0.15, abs(uv.x));
    float negSpaceMask = smoothstep(0.38, 0.2, abs(uv.y));

    const int NUM_THREADS = 16;
    vec3 silkCol = vec3(0.0);
    float amp = uWaveAmp * (0.75 + 0.55 * mid + 0.35 * bass);

    for (int i = 0; i < NUM_THREADS; i++) {
        float fi = float(i) / float(NUM_THREADS - 1);
        float phase = fi * uPhaseSpread * 6.2831853 + drive;
        float env = cos(p.x * 2.2) * 0.5 + 0.5;
        float yWave = sin(p.x * (2.6 + uTwist * 0.8) + phase) * amp * (0.45 + 0.55 * env);
        yWave += sin(p.x * 5.2 - phase * 0.5) * amp * 0.22 * (1.0 + bass * 0.6);

        float d = abs(p.y - yWave);
        float fw = max(fwidth(d), 0.0014);
        float threadCore = smoothstep(fw * 1.9, 0.0, d);
        float threadGlow = exp(-d * 48.0) * 0.12 * uGlow;

        vec3 platinum = vec3(0.92, 0.96, 1.0);
        vec3 iceCyan = vec3(0.24, 0.86, 1.0);
        vec3 sapphire = vec3(0.12, 0.34, 0.96);
        vec3 tone = mix(sapphire, mix(iceCyan, platinum, sin(fi * 3.14159265)), 0.45 + 0.55 * fi);

        silkCol += tone * (threadCore * 0.55 + threadGlow);
    }
    silkCol *= horizFade * negSpaceMask * (0.85 + high * 0.5);

    vec2 m = vec2(abs(uv.x), abs(uv.y));
    float steppedX = floor(m.x * 12.0) / 12.0;
    float archCeiling = 0.26 + 0.14 * (1.0 - steppedX);
    float dArch = abs(m.y - archCeiling);
    float fwArch = max(fwidth(dArch), 0.0018);
    float archLine = smoothstep(fwArch * 2.0, 0.0, dArch) * smoothstep(0.68, 0.28, m.x);

    float dPillar = abs(m.x - 0.58);
    float fwPillar = max(fwidth(dPillar), 0.0018);
    float sweepPulse = pow(0.5 + 0.5 * sin(m.y * 14.0 - drive * 2.0), 8.0) * (0.5 + 1.2 * bass);
    float pillarGlow = (smoothstep(fwPillar * 2.0, 0.0, dPillar) + exp(-dPillar * 35.0) * 0.35 * uGlow) * smoothstep(0.38, 0.08, m.y);

    vec3 archCol = vec3(0.22, 0.72, 1.0) * archLine * 0.65;
    archCol += vec3(0.85, 0.96, 1.0) * pillarGlow * (0.45 + sweepPulse);

    vec3 col = silkCol + archCol;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
