/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kaleidoscopic N-fold harmonic standing-wave strings with 3-band FFT weighting and dark center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed + 0.5));
    float tAnim = loop8 * speedMul;

    const float CENTER_GAP = 0.36;
    float safeZone = smoothstep(CENTER_GAP, CENTER_GAP + 0.04, r);

    float sectorCount = 6.0;
    float sectorWidth = 6.2831853 / sectorCount;
    float foldedAngle = abs(mod(theta + tAnim * 0.0, sectorWidth) - 0.5 * sectorWidth);
    vec2 kUV = vec2(r * cos(foldedAngle), r * sin(foldedAngle));

    float xNorm = clamp((kUV.x - CENTER_GAP) / 0.48, 0.0, 1.0);
    float spanMask = smoothstep(0.0, 0.06, xNorm) * (1.0 - smoothstep(0.94, 1.0, xNorm));

    vec3 col = vec3(0.0);
    float maxStrings = max(uStrings, 4.0);

    for (int i = 0; i < 16; i++) {
        float fi = float(i);
        if (fi < uStrings) {
            float fracIdx = fi / max(maxStrings - 1.0, 1.0);
            float yBase = mix(0.015, 0.24, fracIdx);

            float wLow = smoothstep(0.45, 0.0, fracIdx);
            float wHigh = smoothstep(0.55, 1.0, fracIdx);
            float wMid = clamp(1.0 - wLow - wHigh, 0.0, 1.0);
            float bandEnergy = wLow * lowBand + wMid * midBand + wHigh * highBand;

            float mode = 1.0 + mod(fi, max(floor(uHarmonics + 0.5), 1.0));
            float omega = mode * tAnim;
            float disp = sin(3.14159265 * mode * xNorm) * sin(omega + fi * 0.45) * uAmplitude * (0.45 + 1.35 * bandEnergy);

            float dString = abs(kUV.y - (yBase + disp));
            float core = exp(-dString * dString * 26000.0);
            float halo = exp(-dString * 120.0) * 0.34;

            vec3 cLow = vec3(0.06, 0.88, 1.0);
            vec3 cMid = vec3(0.52, 0.24, 1.0);
            vec3 cHigh = vec3(0.92, 0.98, 1.0);
            vec3 strCol = mix(cLow, cMid, smoothstep(0.0, 0.65, fracIdx));
            strCol = mix(strCol, cHigh, clamp(wHigh * 0.7 + core * 0.55 + bandEnergy * 0.4, 0.0, 1.0));

            col += strCol * (core * (0.85 + bandEnergy * 1.1) + halo) * spanMask;
        }
    }

    float centerRim = exp(-pow((r - (CENTER_GAP + 0.01)) * 90.0, 2.0)) * (0.28 + 0.55 * lowBand);
    col = col * safeZone + vec3(0.20, 0.82, 1.0) * centerRim * smoothstep(CENTER_GAP - 0.015, CENTER_GAP + 0.02, r);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }

    gl_FragColor = vec4(col, alpha);
}
