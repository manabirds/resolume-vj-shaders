/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D-projected Mobius strip topological light ribbon with kaleidoscopic angular sector folding surrounding a clean pitch-black center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.65 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec3 mobiusPoint(float u, float v, float majorR, float twistRate, float twistPh) {
    float halfU = u * 0.5 * twistRate + twistPh;
    float r = majorR + v * cos(halfU);
    return vec3(r * cos(u), r * sin(u), v * sin(halfU));
}

vec2 project3D(vec3 p, float tRot, out float depth) {
    p.xz = rot2(tRot * 0.65) * p.xz;
    p.yz = rot2(0.58 + 0.25 * sin(tRot * 0.5)) * p.yz;
    float zCam = 2.6 - p.z;
    depth = 1.0 / max(zCam, 0.35);
    return p.xy * (1.85 * depth);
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
    float animT = t8 + TIME * uSpeed * 0.5;

    float rad = length(uv);
    float ang = atan(uv.y, uv.x);
    float sec = TAU / 5.0;
    float foldedA = abs(mod(ang + 0.2 * sin(t8), sec) - 0.5 * sec);
    vec2 pFold = mix(uv, vec2(cos(foldedA), sin(foldedA)) * rad, 0.62);

    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.06, rad);

    float majorR = (0.72 + 0.10 * bass) * uScale;
    float halfW = uRibbonWidth * (1.0 + 0.35 * bass);
    float twistPh = animT * 0.5 + med * 1.4;

    vec3 accum = vec3(0.0);
    float aa = max(fwidth(pFold.x) + fwidth(pFold.y), 0.0025);

    const int SAMPLES = 28;
    for (int i = 0; i < SAMPLES; i++) {
        float u0 = (float(i) / float(SAMPLES)) * TAU;
        float u1 = (float(i + 1) / float(SAMPLES)) * TAU;

        float dA0, dB0, dA1, dB1;
        vec2 a0 = project3D(mobiusPoint(u0, halfW, majorR, uTwist, twistPh), t8, dA0);
        vec2 b0 = project3D(mobiusPoint(u0, -halfW, majorR, uTwist, twistPh), t8, dB0);
        vec2 a1 = project3D(mobiusPoint(u1, halfW, majorR, uTwist, twistPh), t8, dA1);
        vec2 b1 = project3D(mobiusPoint(u1, -halfW, majorR, uTwist, twistPh), t8, dB1);

        float distRailA = segDist(pFold, a0, a1);
        float distRailB = segDist(pFold, b0, b1);
        float distRib = segDist(pFold, a0, b0);

        float pulse = 0.45 + 0.55 * pow(0.5 + 0.5 * cos(u0 * 2.0 - t8 * 3.0 - med * 2.0), 3.0);
        float depthAtten = clamp(0.5 * (dA0 + dB0) * 1.45, 0.25, 1.35);

        float railGlow = exp(-distRailA / (0.012 + aa)) + exp(-distRailB / (0.012 + aa));
        float railCore = smoothstep(0.008 + aa, 0.0, min(distRailA, distRailB));
        float ribGlow = exp(-distRib / (0.009 + aa)) * 0.65;

        vec3 railCol = mix(vec3(0.18, 0.72, 1.0), vec3(0.92, 0.28, 0.86), 0.5 + 0.5 * sin(u0 + t8));
        vec3 ribCol = mix(vec3(0.32, 0.35, 1.0), vec3(1.0, 0.85, 0.55), pulse);

        accum += (railCol * railGlow * (0.65 + uGlow) + vec3(0.95) * railCore * (0.6 + high)) * depthAtten * pulse;
        accum += ribCol * ribGlow * depthAtten * (0.5 + 0.5 * uGlow);
    }

    vec3 col = accum * 0.16 * safeMask;
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
