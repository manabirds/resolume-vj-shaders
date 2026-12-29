/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Voronoi impact-glass fracture veins with bilateral mirror architectural arches and vertical edge-sweep pulses over pitch-black transparent shards.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

float voronoiEdge(vec2 x, float tPhase) {
    vec2 n = floor(x);
    vec2 f = fract(x);
    float f1 = 8.0;
    float f2 = 8.0;

    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.42 * sin(tPhase + TAU * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < f1) {
                f2 = f1;
                f1 = d;
            } else if (d < f2) {
                f2 = d;
            }
        }
    }
    return sqrt(f2) - sqrt(f1);
}

vec3 acesApprox(vec3 x) {
    x *= 0.68;
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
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
    float drift = t8 * 0.25 + TIME * uSpeed * 0.2;

    vec2 mUv = vec2(abs(uv.x), uv.y);
    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.055, r);

    float archStep = floor(mUv.x * 5.0) / 5.0;
    float archBand = smoothstep(0.02, 0.0, abs(length(vec2(archStep, mUv.y * 0.85)) - (gap + 0.22)));
    float vertPulse = exp(-abs(mUv.y - sin(t8 + mUv.x * 3.0) * 0.45) * 6.5) * (0.4 + 0.6 * med);

    vec2 radialWarp = vec2(log(max(r, 1e-4)) * 0.55, atan(mUv.y, mUv.x) * 0.95) * uScale;
    vec2 splitOffset = vec2(0.015 * high, -0.01 * high);

    float edgeC = voronoiEdge(radialWarp, drift);
    float edgeR = voronoiEdge(radialWarp + splitOffset, drift);
    float edgeB = voronoiEdge(radialWarp - splitOffset, drift);

    float aa = max(fwidth(edgeC), 0.002);
    float cw = uCrackWidth;

    float veinR = 1.0 - smoothstep(cw * 0.25, cw + aa, edgeR);
    float veinG = 1.0 - smoothstep(cw * 0.25, cw + aa, edgeC);
    float veinB = 1.0 - smoothstep(cw * 0.25, cw + aa, edgeB);

    float core = 1.0 - smoothstep(0.0, cw * 0.38 + aa, edgeC);
    float shockwave = 0.4 + 0.9 * exp(-abs(r - fract(t8 / TAU + bass * 0.35) * 0.95) * 9.0) * (0.3 + bass);

    vec3 cyanVeins = vec3(0.22, 0.74, 0.97) * vec3(veinR, veinG, veinB) * (0.7 + uGlow * 0.85);
    vec3 whiteCore = vec3(0.95, 0.98, 1.0) * core * (0.8 + 0.9 * high);
    vec3 archHighlight = vec3(0.35, 0.82, 1.0) * (archBand * 0.35 + vertPulse * 0.25) * veinG;

    vec3 col = (cyanVeins * shockwave + whiteCore + archHighlight) * safeMask;
    col = acesApprox(col * 1.35);
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
