/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Acoustic cavitation sonoluminescence chamber with kaleidoscopic pressure shells, Fresnel bubble rim, polar plasma tendrils, and dark center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.36, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
#define TAU 6.28318530718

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
    float sum = 0.0;
    float amp = 0.5;
    const int OCT = 4;
    for (int i = 0; i < OCT; i++) {
        float n = valueNoise(p);
        sum += amp * (1.0 - abs(n * 2.0 - 1.0));
        p = mat2(0.8, -0.6, 0.6, 0.8) * p * 2.07 + vec2(1.7, -2.3);
        amp *= 0.52;
    }
    return sum;
}

vec2 sectorFold(vec2 uv, float nFolds, float spin) {
    float r = length(uv);
    float a = atan(uv.y, uv.x + 1e-6) + spin;
    float sec = TAU / nFolds;
    a = abs(mod(a, sec) - 0.5 * sec);
    return r * vec2(cos(a), sin(a));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    vec2 scaledUv = uv / max(uScale, 0.1);
    float r = length(scaledUv);

    float gap = max(uCenterGap, 0.35);
    float collapsePulse = 0.035 * sin(tLoop * 2.0) + 0.055 * bass;
    float bubbleR = gap + 0.04 + collapsePulse;

    // N-fold kaleidoscopic sector folding surrounding the dark acoustic cavitation void
    vec2 folded = sectorFold(scaledUv, 8.0, tLoop * 0.25);
    float fAng = atan(folded.y, folded.x + 1e-6);

    // Dark fluid chamber gradient
    vec3 chamberBg = mix(vec3(0.008, 0.014, 0.035), vec3(0.02, 0.06, 0.14), smoothstep(0.95, 0.2, r));
    chamberBg *= smoothstep(gap * 0.65, gap + 0.06, r);

    // Concentric acoustic compression ripples driven by audioMed
    float wavePhase = (r - bubbleR) * uShockFreq - tLoop * 3.0;
    float rippleR = sin(wavePhase - 0.12 * mid) * exp(-max(r - bubbleR, 0.0) * 2.6);
    float rippleG = sin(wavePhase) * exp(-max(r - bubbleR, 0.0) * 2.4);
    float rippleB = sin(wavePhase + 0.14 + 0.2 * mid) * exp(-max(r - bubbleR, 0.0) * 2.2);
    vec3 shockHalo = pow(clamp(vec3(rippleR, rippleG, rippleB) * 0.5 + 0.5, 0.0, 1.0), vec3(5.0));
    shockHalo *= vec3(0.28, 0.72, 1.15) * (0.45 + 1.1 * mid);

    // Refractive bubble-wall Fresnel rim reflection
    float wallDist = abs(r - bubbleR);
    float aa = max(fwidth(r), 0.002);
    float fresnelRim = exp(-wallDist * (26.0 - 8.0 * bass)) + 0.5 * smoothstep(aa * 2.5, 0.0, wallDist);
    vec3 rimCol = mix(vec3(0.15, 0.88, 1.0), vec3(0.85, 0.96, 1.0), pow(clamp(fresnelRim, 0.0, 1.0), 2.0));

    // Micro-filament plasma corona tendrils (constant 4-octave polar noise)
    vec2 polarCoord = vec2(fAng * 3.2, log(max(r, 0.08)) * 3.6 - tLoop * 1.6);
    float filaments = polarPlasmaFbm(polarCoord * (1.6 + 0.6 * high));
    float coronaMask = smoothstep(gap - 0.01, gap + 0.05, r) * exp(-max(r - bubbleR, 0.0) * 4.5);
    float flashCore = pow(clamp(filaments, 0.0, 1.0), 2.4) * coronaMask * uPlasmaGain * (0.85 + 1.6 * high + 0.8 * bass);

    vec3 plasmaTint = mix(vec3(0.22, 0.55, 1.0), vec3(1.0, 0.72, 0.35), pow(clamp(filaments, 0.0, 1.0), 2.0));
    plasmaTint = mix(plasmaTint, vec3(0.95, 0.98, 1.0), smoothstep(0.55, 0.92, flashCore));

    float outerMask = smoothstep(gap * 0.92, gap + 0.03, r);
    vec3 col = chamberBg + outerMask * (shockHalo + fresnelRim * rimCol * uGlow + flashCore * plasmaTint * (0.7 + uGlow));

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
