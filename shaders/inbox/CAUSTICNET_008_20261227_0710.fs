/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Deep underwater dual-layer optical caustic light network with kaleidoscopic N-fold sector folding around a calm dark center oasis, volumetric depth fog, and RGB prism dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.65 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec2 kaleidoFold(vec2 p, float sectors, float spin) {
    float r = length(p);
    float a = atan(p.y, p.x) + spin;
    float s = TAU / sectors;
    a = abs(mod(a, s) - 0.5 * s);
    return vec2(cos(a), sin(a)) * r;
}

float waveNetwork(vec2 p, float t, float drift) {
    float sum = 0.0;
    const int WAVES = 7;
    for (int i = 0; i < WAVES; i++) {
        float fi = float(i);
        float ang = fi * 0.8975979 + drift * (0.2 + 0.05 * fi);
        vec2 dir = vec2(cos(ang), sin(ang));
        float freq = 1.0 + fi * 0.37;
        float ph = t * (1.0 + 0.25 * mod(fi, 3.0)) + fi * 1.41;
        sum += sin(dot(p, dir) * freq + ph) * (0.52 / (1.0 + 0.22 * fi));
    }
    return sum * 0.45;
}

float causticIntensity(vec2 p, float t, float drift, float focusExp) {
    float w = waveNetwork(p, t, drift);
    float grad = max(fwidth(w), 1e-4);
    float ridge = abs(w) / (1.0 + grad * 0.35);
    return pow(clamp(1.0 / (abs(ridge) + 0.04), 0.0, 24.0), focusExp);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float t8 = fract(TIME * 0.125) * TAU;
    float motionT = t8 + TIME * uSpeed * 0.55;

    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float centerOasis = smoothstep(gap * 0.65, gap + 0.12, r);

    vec2 folded = kaleidoFold(uv, 6.0, 0.12 * sin(t8) + med * 0.35);

    vec2 pNear = vec2(folded.x / (1.0 + 0.28 * abs(folded.y)), folded.y * 1.35) * uScale;
    vec2 pFar = vec2(folded.x * 0.72, folded.y / (1.0 + 0.38 * r)) * (uScale * 1.65) + vec2(0.45, -0.35);

    float disp = uDispersion * (1.0 + 1.4 * high);
    vec2 radDir = uv / max(r, 1e-4);

    float focusExp = uFocus * (1.0 + 0.28 * bass);

    float cR1 = causticIntensity(pNear + radDir * disp, motionT, med, focusExp);
    float cG1 = causticIntensity(pNear, motionT, med, focusExp);
    float cB1 = causticIntensity(pNear - radDir * disp, motionT, med, focusExp);

    float cR2 = causticIntensity(pFar - radDir * disp * 0.8, -motionT * 0.65, -med * 0.7, focusExp * 0.85);
    float cG2 = causticIntensity(pFar, -motionT * 0.65, -med * 0.7, focusExp * 0.85);
    float cB2 = causticIntensity(pFar + radDir * disp * 0.8, -motionT * 0.65, -med * 0.7, focusExp * 0.85);

    vec3 nearCaustic = vec3(cR1, cG1, cB1) * 0.09;
    vec3 farCaustic = vec3(cR2, cG2, cB2) * 0.055;

    float depthFog = exp(-r * 1.15);
    vec3 abyss = mix(vec3(0.008, 0.025, 0.065), vec3(0.02, 0.14, 0.26), depthFog);
    vec3 scatter = vec3(0.04, 0.55, 0.72) * exp(-abs(r - gap) * 3.5) * (0.25 + 0.45 * bass);

    vec3 prismTint = mix(vec3(0.12, 0.82, 0.95), vec3(0.65, 0.48, 1.0), 0.35 + 0.35 * sin(r * 5.0 - t8));
    vec3 lightNet = (nearCaustic * prismTint + farCaustic * vec3(0.15, 0.62, 0.92)) * (0.65 + uGlow * 0.85);
    lightNet *= (1.0 + 0.55 * bass + 0.45 * high);

    vec3 col = abyss + (lightNet + scatter) * centerOasis;
    col = (1.0 - exp(-col * 1.3));

    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
