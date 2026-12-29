/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred epitrochoid and hypotrochoid spirograph halo with thin-film glow, hex-lattice folding, and center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int SEGMENTS = 36;

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float hash21(vec2 p) {
    p = fract(p * vec2(127.1, 311.7));
    p += dot(p, p + 41.3);
    return fract(p.x * p.y);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

vec2 trochoidPoint(float t, float R, float r, float d, float lobePhase) {
    float ratio = (R + r) / max(r, 0.05);
    return vec2(
        (R + r) * cos(t) - d * cos(ratio * t + lobePhase),
        (R + r) * sin(t) - d * sin(ratio * t + lobePhase)
    );
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

float hexLatticeShimmer(vec2 p, float phaseWave) {
    vec2 q = p * 6.8;
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(q, r) - h;
    vec2 b = mod(q - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = floor((q - gv) / h + 0.5);
    float edgeD = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(r)));
    float sparse = step(0.48, hash21(id));
    float diag = 0.5 + 0.5 * sin((p.x + p.y) * 5.2 - phaseWave);
    float aa = max(fwidth(edgeD), 0.004);
    return smoothstep(0.04 + aa, 0.002, abs(edgeD - 0.02)) * sparse * diag;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = shapedFft(audioBass) * uAudioGain;
    float mid = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float safeGap = clamp(uCenterGap, 0.35, 0.85);
    float rad = length(uv);
    float centerMask = smoothstep(safeGap - 0.02, safeGap + 0.06, rad);

    float cyc = TIME * (TAU / 8.0);
    float lobePhase = cyc * (1.0 + uSpeed * 0.6) + mid * 1.35;
    float kRatio = floor(uHarmonicRatio + 0.5);
    float R = (safeGap + 0.16 + bass * 0.06) * uScale;
    float r = R / max(kRatio, 2.0);
    float dArm = r * (1.35 + 0.25 * sin(cyc));

    vec3 col = vec3(0.0);
    float minCurveDist = 10.0;

    for (int i = 0; i < SEGMENTS; i++) {
        float t0 = (float(i) / float(SEGMENTS)) * TAU;
        float t1 = (float(i + 1) / float(SEGMENTS)) * TAU;
        vec2 p0 = trochoidPoint(t0, R, r, dArm, lobePhase);
        vec2 p1 = trochoidPoint(t1, R, r, dArm, lobePhase);
        vec2 q0 = trochoidPoint(t0, R * 0.92, -r * 0.85, dArm * 0.9, -lobePhase * 0.5);
        vec2 q1 = trochoidPoint(t1, R * 0.92, -r * 0.85, dArm * 0.9, -lobePhase * 0.5);

        float dEpi = sdSegment(uv, p0, p1);
        float dHypo = sdSegment(uv, q0, q1);
        minCurveDist = min(minCurveDist, min(dEpi, dHypo));

        float aaE = max(fwidth(dEpi), 0.0025);
        float aaH = max(fwidth(dHypo), 0.0025);
        float lineE = smoothstep(0.014 + aaE, 0.001, dEpi) + exp(-dEpi * 48.0) * 0.35 * uGlow;
        float lineH = smoothstep(0.012 + aaH, 0.001, dHypo) + exp(-dHypo * 52.0) * 0.30 * uGlow;

        float filmPhase = t0 * 2.0 + rad * 14.0 - cyc * 2.0;
        vec3 irid = 0.55 + 0.45 * cos(filmPhase + vec3(0.0, 2.094, 4.188));
        col += irid * (lineE + lineH * 0.8) * (0.7 + high * 0.9);
    }

    float hexShimmer = hexLatticeShimmer(uv, cyc * 2.0);
    col += mix(vec3(0.15, 0.85, 1.0), vec3(0.95, 0.35, 0.92), 0.5 + 0.5 * sin(cyc)) * hexShimmer * exp(-minCurveDist * 7.5) * (0.5 + uGlow * 0.5);
    col *= centerMask * smoothstep(1.22, 0.62, rad);

    vec3 reinhard = (1.0 - exp(-col * 1.3));
    col = mix(acesApprox(col), reinhard, 0.2);
    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
