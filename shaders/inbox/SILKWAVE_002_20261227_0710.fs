/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Horizontal bundle of ultra-fine platinum, ice-cyan, and sapphire harmonic silk filaments with polar logarithmic spiral interference.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.02, "MAX": 0.6 },
    { "NAME": "uPhaseSpread", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.05, "MAX": 1.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float t8 = TIME * (6.28318530718 / 8.0);
    float r = max(length(uv), 0.02);
    float logR = log(r);
    float theta = atan(uv.y, uv.x + 1e-6);

    float spiralA = sin(logR * 7.5 - theta * 2.0 + t8);
    float spiralB = cos(logR * 5.5 + theta * 3.0 - t8);
    float spiralMod = 0.5 + 0.5 * spiralA * spiralB;
    float beatRipple = sin(r * 14.0 - t8 * 2.0) * bass * 0.055;

    const int NUM_THREADS = 16;
    vec3 accum = vec3(0.0);

    for (int i = 0; i < NUM_THREADS; i++) {
        float fi = float(i) / 15.0 - 0.5;
        float phase = fi * uPhaseSpread * 6.28318530718;
        float kFreq = 3.0 * uScale + fi * uTwist;
        float wave = uWaveAmp * (1.0 + mid * 1.45) * sin(uv.x * kFreq - TIME * uSpeed * 1.55 + phase + t8);
        wave += 0.04 * cos(uv.x * 6.2 * uScale + t8 * 2.0 + phase) * spiralMod + beatRipple;

        float targetY = wave * exp(-uv.x * uv.x * 0.52) + fi * 0.042;
        float d = abs(uv.y - targetY);
        float fw = max(fwidth(d), 1e-4);

        float core = 1.0 - smoothstep(0.0, 1.45 * fw, d);
        float halo = exp(-d * 62.0) * 0.34;

        vec3 threadCol = mix(vec3(0.16, 0.42, 0.96), vec3(0.55, 0.92, 1.0), 0.5 + 0.5 * sin(fi * 6.2831853 + t8));
        threadCol = mix(threadCol, vec3(0.95, 0.97, 1.0), 0.45 * (1.0 - abs(fi) * 1.6));
        accum += threadCol * (core * (0.9 + high * 1.1) + halo * (0.7 + bass * 1.2));
    }

    float edge = 0.86;
    float hFade = 1.0 - smoothstep(edge - 0.15, edge, abs(uv.x));
    float vFade = exp(-uv.y * uv.y * 7.5);
    vec3 col = accum * 0.38 * uGlow * hFade * vFade;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
