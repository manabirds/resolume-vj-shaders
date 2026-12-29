/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Acoustic cavitation sonoluminescence fluid chamber with collapsing shock shells, polar plasma tendrils, and DMX transducer perimeter chase",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float valueNoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    float a = hash21(i);
    float b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0));
    float d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float polarPlasmaFbm(vec2 p) {
    const int OCT = 4;
    float sum = 0.0;
    float amp = 0.52;
    mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
    for (int i = 0; i < OCT; i++) {
        sum += amp * valueNoise(p);
        p = rot * p * 2.07 + vec2(1.7, 3.1);
        amp *= 0.5;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.25);

    float bass = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
    float mid = pow(clamp(audioMed * uAudioGain, 0.0, 1.0), 2.5);
    float high = pow(clamp(audioHigh * uAudioGain, 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float pulse = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));
    float r = length(p);
    float ang = atan(p.y, p.x);

    float collapseWave = pow(0.5 + 0.5 * sin(pulse * 2.0), 3.0);
    float bubbleR = 0.24 - 0.09 * collapseWave - 0.05 * bass;

    vec3 chamberBg = mix(vec3(0.005, 0.012, 0.032), vec3(0.015, 0.035, 0.085), exp(-r * 2.4));

    float rimDist = abs(r - bubbleR);
    float fresnel = pow(clamp(r / max(bubbleR, 0.05), 0.0, 1.0), 3.2) * step(r, bubbleR + 0.02);
    float rimLine = exp(-rimDist * 65.0) + fresnel * 0.55;

    float shockArg = r * uShockFreq - pulse * 3.0 - bass * 2.5;
    float shockShellR = exp(-abs(sin(shockArg * 1.03)) * 9.0);
    float shockShellG = exp(-abs(sin(shockArg)) * 9.5);
    float shockShellB = exp(-abs(sin(shockArg * 0.97)) * 9.0);
    vec3 shockCol = vec3(shockShellR * 0.35, shockShellG * 0.72, shockShellB * 1.15);
    shockCol *= smoothstep(0.04, 0.22, r) * exp(-r * 2.1) * (0.45 + mid * 1.1);

    vec2 polarCoord = vec2(ang * 2.546479, r * 7.5 - pulse * 1.5);
    float tendrils = polarPlasmaFbm(polarCoord + vec2(0.0, sin(ang * 3.0) * 0.6));
    float filament = pow(clamp(1.0 - abs(tendrils - 0.5) * 4.2, 0.0, 1.0), 2.8);
    float coronaMask = exp(-r * 5.2) * (0.65 + high * 1.35) * uPlasmaGain;

    float starRays = pow(abs(cos(ang * 3.0 + pulse * 0.5)), 16.0) * exp(-r * 14.0);
    float coreFlash = exp(-r * (22.0 - 8.0 * collapseWave)) * (0.9 + 1.4 * collapseWave + bass);

    vec3 plasmaCol = vec3(0.45, 0.82, 1.0) * (filament * coronaMask + rimLine * 0.65);
    plasmaCol += vec3(0.95, 0.98, 1.0) * (coreFlash + starRays * 0.9);
    plasmaCol += vec3(0.65, 0.28, 1.0) * pow(filament, 2.0) * coronaMask * 0.6;

    float railR = 0.455;
    float dRail = abs(length(uv) - railR);
    float cellCount = 36.0;
    float cellIdx = floor((atan(uv.y, uv.x) + 3.14159265) / 6.2831853 * cellCount);
    float cellLocal = fract((atan(uv.y, uv.x) + 3.14159265) / 6.2831853 * cellCount) - 0.5;
    float cellPhase = hash21(vec2(cellIdx, 7.13));
    float dmxPulse = pow(max(0.0, sin(cellPhase * 6.2831853 - pulse * 2.0 + collapseWave * 2.5)), 5.0);
    float segCut = smoothstep(0.44, 0.24, abs(cellLocal));

    float railCore = exp(-dRail * 120.0) * (0.35 + 1.15 * dmxPulse);
    float railHalo = exp(-dRail * 18.0) * (0.1 + 0.6 * dmxPulse) * uGlow;
    vec3 dmxCol = mix(vec3(0.12, 0.48, 1.0), vec3(0.85, 0.95, 1.0), dmxPulse) * (railCore + railHalo) * segCut;

    vec3 col = chamberBg + shockCol + plasmaCol * (0.65 + 0.65 * uGlow) + dmxCol;
    col = (1.0 - exp(-col * 1.3));

    gl_FragColor = vec4(col, 1.0);
}
