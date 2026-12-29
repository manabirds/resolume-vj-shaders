/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "SONOLUM - Layer 4 acoustic cavitation sonoluminescence with collapsing pressure-wave shells, Fresnel bubble rim, domain-warped polar plasma tendrils, and incandescent core flash.",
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

float polarNoise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash21(i);
    float b = hash21(i + vec2(1.0, 0.0));
    float c = hash21(i + vec2(0.0, 1.0));
    float d = hash21(i + vec2(1.0, 1.0));
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float plasmaTendrilFbm(vec2 uv, float phase) {
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float acc = 0.0;
    float amp = 0.5;
    for (int i = 0; i < OCT; i++) {
        float freq = pow(2.0, float(i));
        vec2 polarP = vec2(a / TAU * 6.0 * freq, r * 4.5 * freq - phase * 1.4);
        acc += amp * polarNoise(polarP);
        amp *= 0.5;
    }
    return acc;
}

vec2 cavitationWarp(vec2 p, float phase) {
    vec2 w = p;
    for (int i = 0; i < 3; i++) {
        float k = 3.0 * pow(1.7, float(i));
        w += (0.028 / pow(1.85, float(i))) * vec2(
            sin(w.y * k + phase * float(i + 1)),
            cos(w.x * k - phase * float(i + 1))
        );
    }
    return w;
}

float acousticShellField(vec2 p, float phase, float shockF, float bubbleR) {
    vec2 w = cavitationWarp(p, phase);
    float r = length(w);
    return sin((r - bubbleR) * shockF - phase * 3.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    vec2 p = uv / max(uScale, 0.25);
    float r = length(p);
    float phase = tau8 * max(0.25, uSpeed);

    float collapseWave = pow(0.5 + 0.5 * sin(tau8 * 2.0), 3.0);
    float breath = 1.0 - 0.22 * collapseWave - 0.14 * bass;
    float bubbleR = 0.28 * breath;

    float eps = 0.0025;
    float shC = acousticShellField(p, phase, uShockFreq + med * 6.0, bubbleR);
    float shX = acousticShellField(p + vec2(eps, 0.0), phase, uShockFreq + med * 6.0, bubbleR);
    float shY = acousticShellField(p + vec2(0.0, eps), phase, uShockFreq + med * 6.0, bubbleR);
    float shGrad = max(length(vec2(shX - shC, shY - shC) / eps), 0.0001);
    float isoFilament = exp(-(abs(shC) / shGrad) * 30.0) * smoothstep(0.95, 0.18, r);

    float rippleR = sin((r - 0.014) * uShockFreq - phase * 3.0);
    float rippleB = sin((r + 0.014) * uShockFreq - phase * 3.0);
    vec3 shockHalo = vec3(
        pow(max(rippleR, 0.0), 4.0) * 0.35,
        pow(max(shC, 0.0), 4.0) * 0.65,
        pow(max(rippleB, 0.0), 4.0) * 1.0
    ) * exp(-r * 2.1);

    float fresnelRim = exp(-abs(r - bubbleR) * 42.0) * (0.75 + 0.85 * uGlow);
    float bubbleInterior = smoothstep(bubbleR + 0.02, 0.0, r);
    float tendril = plasmaTendrilFbm(p * (1.6 + 0.5 * high), phase);
    float corona = exp(-r * (6.5 - 2.2 * collapseWave)) * (0.55 + 1.15 * tendril) * (uPlasmaGain + 0.85 * high);
    float starCore = exp(-r * (24.0 - 10.0 * collapseWave)) * (1.4 + 1.8 * collapseWave + 1.4 * bass) * uPlasmaGain;

    vec3 fluidBg = mix(vec3(0.01, 0.025, 0.06), vec3(0.03, 0.08, 0.18), exp(-r * 1.8));
    vec3 cerenkovBlue = vec3(0.14, 0.62, 1.0);
    vec3 plasmaViolet = vec3(0.55, 0.32, 1.0);
    vec3 incandescentCore = vec3(1.0, 0.92, 0.82);

    vec3 col = fluidBg;
    col += shockHalo * (0.55 + 0.75 * med) * uGlow;
    col += mix(cerenkovBlue, plasmaViolet, 0.45) * isoFilament * (0.45 + 0.6 * med);
    col += cerenkovBlue * fresnelRim * (1.0 + 0.6 * bubbleInterior);
    col += mix(cerenkovBlue, plasmaViolet, tendril) * corona;
    col += incandescentCore * starCore;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
