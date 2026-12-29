/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] 5-fold aperiodic Penrose quasicrystal lattice carved from obsidian glass with hyperbolic circle-inversion geodesic folding, perimeter shimmer, and glowing cyan, indigo, and champagne gold ridges.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uHypWarp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec2 hyperbolicFold(vec2 p, float warpAmt, out float arcDist) {
    vec2 z = p;
    arcDist = 10.0;
    const int HYP_FOLDS = 6;
    for (int i = 0; i < HYP_FOLDS; i++) {
        float fi = float(i);
        float a = fi * (TAU / 5.0);
        vec2 c = vec2(cos(a), sin(a)) * 1.25;
        vec2 d = z - c;
        float d2 = max(dot(d, d), 1e-5);
        float r2 = 0.64;
        arcDist = min(arcDist, abs(sqrt(d2) - sqrt(r2)));
        if (d2 < r2) {
            z = c + d * (r2 / d2);
        }
    }
    return mix(p, z, warpAmt);
}

float penroseWaves(vec2 p, float phaseDrift) {
    float sum = 0.0;
    const int WAVES = 5;
    for (int k = 0; k < WAVES; k++) {
        float fk = float(k);
        float ang = fk * (TAU / 5.0);
        vec2 dir = vec2(cos(ang), sin(ang));
        sum += cos(dot(p, dir) + phaseDrift + fk * 0.6180339887);
    }
    return sum;
}

vec3 acesApprox(vec3 x) {
    x *= 0.65;
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float t8 = fract(TIME * 0.125) * TAU;
    float phaseDrift = sin(t8) * 1.2 + TIME * uSpeed * 0.45 + med * 1.6;

    float arcDist;
    vec2 hypUv = hyperbolicFold(uv, uHypWarp, arcDist);

    float scaleDyn = uScale * (1.0 + 0.12 * bass);
    float qField = penroseWaves(hypUv * scaleDyn, phaseDrift);

    float fw = max(fwidth(qField), 1e-4);
    float seamDist = abs(fract(qField * 0.5 + 0.5) - 0.5) / max(fw * 0.5, 0.025);
    float seam = exp(-pow(seamDist * 0.9, 1.5));

    float arcFw = max(fwidth(arcDist), 1e-4);
    float geoSeam = exp(-arcDist / (0.015 + arcFw)) * uHypWarp;

    float r = length(uv);
    float perimShimmer = exp(-abs(r - 0.72) * 8.0) * (0.3 + 0.9 * high);

    vec3 cObsidian = vec3(0.0196, 0.0275, 0.0706);
    vec3 cCyan = vec3(0.0235, 0.7137, 0.8314);
    vec3 cIndigo = vec3(0.3098, 0.2745, 0.8980);
    vec3 cGold = vec3(0.9608, 0.7686, 0.4118);

    float facetShade = 0.5 + 0.5 * sin(qField * 1.618 + t8);
    vec3 glassBase = mix(cObsidian, cIndigo * 0.42, facetShade * 0.7);

    vec3 ridgeHue = mix(cCyan, cIndigo, 0.5 + 0.5 * cos(qField + r * 3.0));
    ridgeHue = mix(ridgeHue, cGold, clamp(uGoldMix + 0.35 * bass, 0.0, 1.0));

    vec3 glowLines = ridgeHue * (seam * (0.75 + uGlow * 0.9) + geoSeam * 0.85) * (1.0 + 0.45 * bass);
    vec3 perimeter = mix(cCyan, cGold, uGoldMix) * perimShimmer;

    vec3 col = glassBase + glowLines + perimeter;
    col = acesApprox(col * 1.35);
    col = (1.0 - exp(-col * 1.3));

    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
