/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Crisscrossing symmetrical stage laser beams with DMX-style segmented perimeter pixel chase, multi-layer core and halo bloom, and additive white-hot intersections. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.012, "MIN": 0.003, "MAX": 0.04 },
    { "NAME": "uEmitterSpread", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.15, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float dmxCellHash(float n) {
    return fract(sin(n * 127.1 + 31.7) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y) / max(uScale, 0.15);

    float lowBeat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midDrive = clamp(max(uAudioMid, audioMed), 0.0, 1.0);
    float highSpark = clamp(max(uAudioHigh, audioHigh), 0.0, 1.0);

    float loopT = TIME * 0.78539816 * uSpeed;
    float aa = max(length(fwidth(p)), 0.0018);

    const int NUM_BEAMS = 6;
    vec3 beamAccum = vec3(0.0);

    vec3 colCyan = vec3(0.04, 0.88, 1.00);
    vec3 colSapphire = vec3(0.14, 0.38, 1.00);
    vec3 colMagenta = vec3(0.92, 0.18, 0.96);

    // DMX perimeter emitter rail chase along top and side bars
    float railCell = floor((p.x + p.y) * 16.0 - loopT * 4.0);
    float railGate = step(0.32, dmxCellHash(railCell));
    float dTopRail = abs(p.y - 0.54);
    float dSideRail = abs(p.x - (0.35 + uEmitterSpread * 0.55));
    float perimeterBar = (smoothstep(0.008 + aa, 0.0, dTopRail) + smoothstep(0.008 + aa, 0.0, dSideRail)) * (0.25 + 0.75 * railGate);
    beamAccum += mix(colSapphire, colCyan, railGate) * perimeterBar * 0.45;

    for (int i = 0; i < NUM_BEAMS; i++) {
        float fi = float(i);
        float fracIdx = fi / float(NUM_BEAMS - 1);

        // Alternate top-corner and side-rail emitters
        vec2 emitter = (mod(fi, 2.0) < 0.5)
            ? vec2(0.18 + fracIdx * uEmitterSpread * 0.85, 0.54)
            : vec2(0.35 + uEmitterSpread * 0.55, 0.44 - fracIdx * 0.78);

        float baseAng = -2.25 + fracIdx * 0.75;
        float sweep = uSweepAmp * sin(loopT * (1.0 + mod(fi, 3.0)) + fi * 1.0471975 + midDrive * 1.4);
        float ang = baseAng + sweep;
        vec2 dir = vec2(cos(ang), sin(ang));
        vec2 perp = vec2(-dir.y, dir.x);

        vec2 rel = p - emitter;
        float along = dot(rel, dir);
        float dRay = abs(dot(rel, perp));
        float forwardMask = smoothstep(-0.02, 0.06, along);

        // Segmented DMX pixel chase along beam ray
        float segCoord = along * 14.0 - loopT * (5.0 + fi);
        float segIdx = floor(segCoord);
        float segFrac = fract(segCoord);
        float cellRand = dmxCellHash(segIdx + fi * 19.3);
        float dmxMask = mix(0.45, 1.15, step(0.38 - 0.25 * lowBeat, cellRand)) * (0.7 + 0.3 * sin(segFrac * 3.1415926));

        float wCore = uBeamWidth * (0.85 + 0.45 * lowBeat);
        float core = smoothstep(wCore + aa, 0.0, dRay);
        float halo1 = exp(-dRay / max(wCore * 3.8, 0.004)) * 0.55;
        float halo2 = exp(-dRay / max(wCore * 11.0, 0.012)) * 0.22;

        vec3 beamHue = mix(colCyan, colSapphire, mod(fi, 2.0));
        beamHue = mix(beamHue, colMagenta, smoothstep(0.25, 0.95, fracIdx) * (0.65 + 0.35 * highSpark));

        float emitterDot = exp(-length(rel) * 45.0) * (0.6 + 0.8 * lowBeat);
        beamAccum += beamHue * (core + halo1 + halo2) * forwardMask * dmxMask;
        beamAccum += vec3(0.92, 0.98, 1.00) * emitterDot * 0.7;
    }

    vec3 col = beamAccum * (0.62 + uGlow * 0.92) * (1.0 + 0.45 * lowBeat);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
