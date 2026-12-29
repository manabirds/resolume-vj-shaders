/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Acoustic cavitation sonoluminescence fluid chamber with collapsing pressure shells, plasma core, and hex-lattice standing waves [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int OCT = 4;

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float polarNoise(vec2 p, float phaseShift) {
    float acc = 0.0;
    float amp = 0.5;
    float freq = 2.0;
    for (int i = 0; i < OCT; i++) {
        vec2 q = p * freq + vec2(cos(phaseShift + float(i)), sin(phaseShift - float(i)));
        vec2 iCell = floor(q);
        vec2 fCell = fract(q);
        fCell = fCell * fCell * (3.0 - 2.0 * fCell);
        float a = hash21(iCell);
        float b = hash21(iCell + vec2(1.0, 0.0));
        float c = hash21(iCell + vec2(0.0, 1.0));
        float d = hash21(iCell + vec2(1.0, 1.0));
        acc += amp * mix(mix(a, b, fCell.x), mix(c, d, fCell.x), fCell.y);
        freq *= 2.05;
        amp *= 0.5;
    }
    return acc;
}

float hexCavitationGrid(vec2 p, float wavePhase) {
    vec2 q = p * 7.5;
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(q, r) - h;
    vec2 b = mod(q - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = floor((q - gv) / h + 0.5);
    float hexBorder = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(r)));
    float sparse = step(0.45, hash21(id));
    float diag = 0.5 + 0.5 * sin((p.x + p.y) * 5.0 - wavePhase);
    float aa = max(fwidth(hexBorder), 0.004);
    return smoothstep(0.05 + aa, 0.002, abs(hexBorder - 0.02)) * sparse * diag;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float cyc = TIME * (TAU / 8.0);
    float phaseDrive = cyc * (1.0 + uSpeed * 0.5);
    vec2 p = uv / max(uScale, 0.25);

    float r = length(p);
    float ang = atan(p.y, p.x);

    float collapseCycle = pow(0.5 + 0.5 * cos(cyc * 2.0 + bass * 2.5), 4.0);
    float bubbleRad = mix(0.28, 0.09, collapseCycle) + 0.04 * bass;
    float rimDist = abs(r - bubbleRad);
    float fresnelRim = exp(-rimDist * 38.0) * (0.65 + 0.65 * pow(clamp(r / max(bubbleRad, 0.05), 0.0, 1.2), 2.0));

    float tendrilNoise = polarNoise(vec2(cos(ang * 3.0), sin(ang * 3.0)) + p * 2.2, phaseDrive);
    float crackle = pow(max(tendrilNoise, 0.0), 2.2) * (0.5 + high * 1.4);
    float plasmaCore = exp(-r * (14.0 - collapseCycle * 7.5)) * uPlasmaGain * (0.9 + collapseCycle * 1.6 + bass);
    float starRays = exp(-abs(sin(ang * 6.0 + tendrilNoise * 2.5)) * 10.0) * exp(-r * 6.5) * (0.4 + high * 1.2);

    float shockPhase = r * uShockFreq - phaseDrive * 2.0 - mid * 1.6;
    float shockWaveR = pow(0.5 + 0.5 * sin(shockPhase - 0.18), 5.0);
    float shockWaveG = pow(0.5 + 0.5 * sin(shockPhase), 5.0);
    float shockWaveB = pow(0.5 + 0.5 * sin(shockPhase + 0.18), 5.0);
    vec3 shockCol = vec3(shockWaveR, shockWaveG, shockWaveB) * exp(-r * 1.45) * (0.35 + mid * 0.7);

    float hexStanding = hexCavitationGrid(p, phaseDrive * 2.0);
    vec3 fluidBg = mix(vec3(0.01, 0.03, 0.09), vec3(0.03, 0.11, 0.24), exp(-r * 1.8));
    vec3 coreCol = mix(vec3(0.25, 0.72, 1.0), vec3(1.0, 0.88, 0.62), clamp(plasmaCore * 0.65, 0.0, 1.0)) * (plasmaCore + starRays);
    vec3 rimCol = mix(vec3(0.12, 0.85, 0.98), vec3(0.72, 0.35, 1.0), tendrilNoise) * fresnelRim * (0.8 + uGlow * 0.7);
    vec3 tendrilCol = vec3(0.32, 0.82, 1.0) * crackle * exp(-r * 3.8) * uPlasmaGain;

    vec3 col = fluidBg + coreCol + rimCol + tendrilCol + shockCol * vec3(0.35, 0.75, 1.0);
    col += vec3(0.18, 0.65, 0.95) * hexStanding * exp(-r * 0.9) * (0.25 + 0.45 * uGlow);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
