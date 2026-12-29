/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Radial glowing optical fiber strands with polar logarithmic spiral symmetry, counter-rotating radial interference, pinpoint tip sparks, data pulses, and center logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uFiberCount", "TYPE": "float", "DEFAULT": 48.0, "MIN": 32.0, "MAX": 64.0 },
    { "NAME": "uTipCurl", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float fiberHash(float n) {
    return fract(sin(n * 91.3458 + 17.13) * 47453.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.2);

    float lowBeat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midDrive = clamp(max(uAudioMid, audioMed), 0.0, 1.0);
    float highSpark = clamp(max(uAudioHigh, audioHigh), 0.0, 1.0);

    float loopT = TIME * 0.78539816 * uSpeed;
    float r = length(p);
    float theta = atan(p.y, p.x);

    float countInt = floor(clamp(uFiberCount, 32.0, 64.0) + 0.5);
    float logR = log(max(r / max(uCenterGap, 0.1), 0.25));
    float curlA = uTipCurl * (0.45 * logR + 0.18 * sin(loopT + r * 3.0));
    float curlB = -uTipCurl * (0.35 * logR + 0.14 * cos(loopT - r * 3.5));

    // Continuous angular waves avoid atan seam artifacts with fwidth
    float angPhaseA = countInt * (theta + curlA) + loopT * (0.5 + midDrive);
    float angPhaseB = countInt * (theta + curlB) - loopT * 0.5;

    float waveA = sin(angPhaseA);
    float waveB = sin(angPhaseB);
    float gradA = max(fwidth(angPhaseA), 1e-4);
    float gradB = max(fwidth(angPhaseB), 1e-4);

    float strandA = smoothstep(1.8, 0.3, abs(waveA) / gradA) + 0.35 * exp(-abs(waveA) / gradA * 0.5);
    float strandB = smoothstep(1.8, 0.3, abs(waveB) / gradB) + 0.30 * exp(-abs(waveB) / gradB * 0.55);

    // Sector ID quantized on continuous wrapped phase for tip length variation
    float sectorId = floor(mod((theta + curlA) * countInt / 6.2831853 + countInt, countInt));
    float tipRand = fiberHash(sectorId);
    float tipRadius = uCenterGap + 0.28 + 0.30 * tipRand + 0.08 * lowBeat;

    // Outward data pulses & counter-propagating beat ripples
    float pulseSpeed = floor(uPulseRate + 0.5);
    float dataPulse = pow(0.5 + 0.5 * sin(r * 18.0 - loopT * pulseSpeed * 2.0 + tipRand * 6.2831853), 4.0);
    float beatRipple = 0.5 + 0.5 * sin(r * 14.0 + loopT * 2.0);
    float radialInterference = mix(0.65, 1.35, beatRipple * (0.4 + 0.9 * lowBeat));

    float innerMask = smoothstep(uCenterGap - 0.025, uCenterGap + 0.04, r);
    float outerMask = 1.0 - smoothstep(tipRadius - 0.04, tipRadius + 0.02, r);
    float outerMaskB = 1.0 - smoothstep(tipRadius * 0.88 - 0.04, tipRadius * 0.88 + 0.02, r);

    // Pinpoint sparkling tip dots at strand ends
    float tipRing = exp(-abs(r - tipRadius) * 65.0);
    float tipAngular = exp(-abs(waveA) * 3.8);
    float tipSpark = tipRing * tipAngular * (0.65 + 1.45 * highSpark + 0.7 * lowBeat);

    vec3 colCyan = vec3(0.06, 0.86, 1.00);
    vec3 colEmerald = vec3(0.08, 0.98, 0.72);
    vec3 colWhite = vec3(0.95, 0.99, 1.00);

    vec3 fiberCol = mix(colCyan, colEmerald, tipRand * 0.7 + 0.3 * sin(r * 6.0 - loopT)) * strandA * outerMask;
    fiberCol += colCyan * strandB * outerMaskB * 0.42;
    fiberCol *= (0.45 + 0.95 * dataPulse) * radialInterference;
    fiberCol += colWhite * tipSpark * 1.35;

    vec3 col = fiberCol * innerMask * (0.7 + uGlow * 0.95);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
