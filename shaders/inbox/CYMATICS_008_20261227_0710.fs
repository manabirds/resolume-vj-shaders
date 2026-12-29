/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular drumhead Bessel-function cymatic standing-wave nodal filaments with kaleidoscopic N-fold sector folding around a pitch-black center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

float besselAsymp(float x, float order) {
    float ax = max(x, 0.001);
    float core = pow(clamp(ax * 0.25, 0.0, 1.0), min(order * 0.35, 3.0));
    float env = sqrt(2.0 / (PI * (ax + 0.85)));
    float wave = cos(ax - order * 0.5 * PI - 0.25 * PI);
    return mix(core, env * wave, smoothstep(0.2, 2.2, ax));
}

vec2 foldSector(vec2 p, float sectors, float rotAngle) {
    float r = length(p);
    float a = atan(p.y, p.x) + rotAngle;
    float sec = TAU / max(sectors, 2.0);
    a = mod(a, sec) - 0.5 * sec;
    a = abs(a);
    return vec2(cos(a), sin(a)) * r;
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float t8 = fract(TIME * 0.125) * TAU;
    float phaseTime = t8 + TIME * uSpeed * 0.45;

    float folds = floor(uAngularOrder + 0.5);
    vec2 kUv = foldSector(uv, folds, 0.15 * sin(t8) + med * 0.55);

    float r = length(kUv);
    float theta = atan(kUv.y, kUv.x);

    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.055, r);
    float outerFade = 1.0 - smoothstep(0.68, 0.96, r);

    float radialDrive = uRadialFreq * (1.0 + 0.22 * bass);
    float field = 0.0;
    float overtone = 0.0;

    const int MODES = 5;
    for (int i = 0; i < MODES; i++) {
        float fi = float(i);
        float n = folds + fi * 2.0;
        float kr = radialDrive * (r - gap * 0.35) * (1.0 + fi * 0.28);
        float phi = phaseTime * (1.0 + 0.35 * fi) + med * (1.2 + fi * 0.4);
        float modeVal = besselAsymp(kr, n) * cos(n * theta * 0.5 + phi);
        float weight = 1.0 / (1.0 + fi * 0.55);
        field += modeVal * weight;
        overtone += abs(modeVal) * (0.2 + 0.8 * fi / 4.0);
    }

    float grad = max(fwidth(field), 1e-4);
    float nodalDist = abs(field) / grad;
    float filament = exp(-pow(nodalDist * 0.72, 1.35));
    float crispCore = 1.0 - smoothstep(0.0, 1.6, nodalDist);
    float harmonicHalo = exp(-abs(field) * (3.2 - 1.2 * min(uGlow, 1.2))) * 0.45;

    float ringPulse = 0.5 + 0.5 * cos(r * 22.0 - t8 * 2.0 - bass * 3.0);
    vec3 cTeal = vec3(0.05, 0.78, 0.88);
    vec3 cViolet = vec3(0.46, 0.28, 0.98);
    vec3 cGold = vec3(1.0, 0.82, 0.46);

    vec3 tone = mix(cViolet, cTeal, clamp(overtone * 0.42 + 0.25 * ringPulse, 0.0, 1.0));
    tone = mix(tone, cGold, clamp(high * 0.65 + crispCore * 0.38, 0.0, 1.0));

    float energy = (filament * (0.95 + 0.9 * uGlow) + crispCore * 0.85 + harmonicHalo * uGlow);
    energy *= (1.0 + 0.45 * high + 0.35 * bass);

    vec3 col = tone * energy * safeMask * outerFade;
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
