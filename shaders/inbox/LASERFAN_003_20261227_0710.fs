/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric upward laser beam fans with segmented DMX-style rail pixel chase, quantized cell phase hash, and multi-layer core+halo bloom.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
        { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 },
        { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
        { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
        { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
    ]
}*/
float hashCell(float n) {
    return fract(sin(n * 127.1 + 31.7) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);

    float loopPhase = TIME * 0.78539816;
    float t = TIME * uSpeed;
    float highAudio = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

    vec3 col = vec3(0.0);
    float pairCount = ceil(uEmitterCount * 0.5);

    for (int i = 0; i < 4; i++) {
        if (float(i) * 2.0 < uEmitterCount) {
            float fi = float(i);
            float emitX = 0.14 + (fi / max(pairCount - 1.0, 1.0)) * 0.58;
            vec2 origin = vec2(emitX, -0.46);
            vec2 rel = p - origin;

            if (rel.y > 0.0) {
                float dist = length(rel);
                float ang = atan(rel.x, rel.y);
                float swing = 0.42 * sin(t * 1.15 + fi * 1.3 + loopPhase);
                float fanAng = (ang - swing) / max(uFanSpread, 0.15);

                float envMask = smoothstep(1.05, 0.65, abs(fanAng));
                float rayCoord = fanAng * uBeamDensity;
                float rayCell = abs(fract(rayCoord) - 0.5);

                float rayCore = exp(-rayCell * 26.0);
                float rayHalo = exp(-rayCell * 7.5) * 0.45;
                float distAtten = exp(-dist * 1.35);

                vec3 cyan = vec3(0.08, 0.92, 1.0);
                vec3 emerald = vec3(0.12, 0.98, 0.64);
                vec3 whiteCore = vec3(0.96, 1.0, 1.0);

                vec3 beamTint = mix(cyan, emerald, mod(fi, 2.0) * 0.7);
                float flash = 1.0 + highAudio * 2.2;
                col += (beamTint * (rayHalo + rayCore * 0.85) + whiteCore * rayCore * 0.8) * envMask * distAtten * flash;
            }

            float emitterSpot = exp(-length(p - origin) * 28.0);
            col += vec3(0.85, 0.98, 1.0) * emitterSpot * (0.7 + highAudio);
        }
    }

    float railDist = abs(p.y + 0.46);
    float cellIdx = floor(p.x * 26.0);
    float cellLocal = abs(fract(p.x * 26.0) - 0.5);
    float cellPhase = fract(hashCell(cellIdx) + t * 0.65 + loopPhase * 0.3183);
    float chaseGate = smoothstep(0.55, 0.95, 0.5 + 0.5 * cos(cellPhase * 6.2831853));
    float railCore = exp(-railDist * 95.0) * smoothstep(0.46, 0.2, cellLocal);
    float railHalo = exp(-railDist * 22.0) * 0.4;
    col += mix(vec3(0.1, 0.9, 1.0), vec3(0.95, 1.0, 0.98), chaseGate) * (railCore * (0.4 + chaseGate * 1.4) + railHalo * chaseGate);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
