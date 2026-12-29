/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mobius strip topological 3D light ribbon with hexagonal lattice folding and diagonal phase wave [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "uRibbonWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.55 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int SAMPLES = 28;

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec3 mobiusPoint(float theta, float wOffset, float twistVal, float rotY, float rotX) {
    float halfTwist = twistVal * 0.5 * theta;
    float r = 0.62 + wOffset * cos(halfTwist);
    vec3 p = vec3(r * cos(theta), r * sin(theta), wOffset * sin(halfTwist));
    p.xz = rot2(rotY) * p.xz;
    p.yz = rot2(rotX) * p.yz;
    return p;
}

vec2 project3D(vec3 p, out float depthAtten) {
    float persp = 2.4 / max(2.4 - p.z, 0.55);
    depthAtten = clamp((p.z + 1.1) * 0.55, 0.18, 1.25);
    return p.xy * persp;
}

float hexLatticeMask(vec2 p, float scaleFactor, float wavePhase) {
    vec2 q = p * scaleFactor;
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(q, r) - h;
    vec2 b = mod(q - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 cellId = floor((q - gv) / h + 0.5);
    float edgeDist = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(r)));
    float sparse = step(0.42, hash21(cellId));
    float diagWave = 0.5 + 0.5 * sin((p.x + p.y) * 5.5 - wavePhase);
    float aa = max(fwidth(edgeDist), 0.004);
    float hexLine = smoothstep(0.06 + aa, 0.0, abs(edgeDist - 0.04));
    return hexLine * sparse * (0.35 + 0.65 * diagWave);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loopAngle = TIME * (TAU / 8.0);
    float twistShift = loopAngle * (0.5 + uSpeed * 0.65) + mid * 1.4;
    float rotY = loopAngle + uSpeed * 0.4 * sin(loopAngle);
    float rotX = 0.55 + 0.35 * cos(loopAngle * 2.0 + mid * 0.8);
    float width = (uRibbonWidth + bass * 0.14) * uScale;
    float twistAmt = floor(uTwist * 2.0 + 0.5) * 0.5;

    vec2 p = uv / max(uScale, 0.25);
    vec3 col = vec3(0.0);
    float minRibbonDist = 10.0;
    float latticeMod = hexLatticeMask(p, 7.5, loopAngle * 2.0 + uSpeed * 1.2);

    for (int i = 0; i < SAMPLES; i++) {
        float t0 = (float(i) / float(SAMPLES)) * TAU;
        float t1 = (float(i + 1) / float(SAMPLES)) * TAU;

        float dA0, dA1, dB0, dB1;
        vec2 rA0 = project3D(mobiusPoint(t0, width, twistAmt, rotY, rotX), dA0);
        vec2 rA1 = project3D(mobiusPoint(t1, width, twistAmt, rotY, rotX), dA1);
        vec2 rB0 = project3D(mobiusPoint(t0, -width, twistAmt, rotY, rotX), dB0);
        vec2 rB1 = project3D(mobiusPoint(t1, -width, twistAmt, rotY, rotX), dB1);

        float distRailA = sdSegment(p, rA0, rA1);
        float distRailB = sdSegment(p, rB0, rB1);
        float distRib = sdSegment(p, rA0, rB0);
        minRibbonDist = min(minRibbonDist, min(distRailA, distRailB));

        float aaA = max(fwidth(distRailA), 0.0025);
        float aaB = max(fwidth(distRailB), 0.0025);
        float aaR = max(fwidth(distRib), 0.0025);

        float railGlowA = smoothstep(0.018 + aaA, 0.001, distRailA) + exp(-distRailA * 52.0) * 0.42 * uGlow;
        float railGlowB = smoothstep(0.018 + aaB, 0.001, distRailB) + exp(-distRailB * 52.0) * 0.42 * uGlow;
        float ribGlow = smoothstep(0.012 + aaR, 0.001, distRib) * 0.72 + exp(-distRib * 68.0) * 0.25 * uGlow;

        float pulse = 0.45 + 0.55 * pow(0.5 + 0.5 * sin(t0 * 3.0 - twistShift * 2.0), 3.0);
        float diagSweep = 0.5 + 0.5 * sin((p.x + p.y) * 4.5 - loopAngle * 2.0);

        vec3 toneA = mix(vec3(0.08, 0.58, 1.0), vec3(0.95, 0.22, 0.85), 0.5 + 0.5 * sin(t0 + loopAngle));
        vec3 toneB = mix(vec3(0.15, 0.95, 0.85), vec3(1.0, 0.65, 0.25), 0.5 + 0.5 * cos(t0 - loopAngle));
        vec3 glint = vec3(0.85, 0.95, 1.0) * high * 1.4;

        col += (toneA * railGlowA * dA0 + toneB * railGlowB * dB0) * (pulse + diagSweep * 0.4 + bass * 0.8);
        col += mix(toneA, toneB, 0.5) * ribGlow * 0.5 * (dA0 + dB0) * (0.6 + latticeMod * 0.9);
        col += glint * exp(-min(distRailA, distRailB) * 90.0) * (0.4 + diagSweep);
    }

    float ribbonHalo = exp(-minRibbonDist * 14.0) * latticeMod * (0.45 + uGlow * 0.65);
    col += mix(vec3(0.12, 0.42, 0.95), vec3(0.92, 0.35, 0.98), 0.5 + 0.5 * sin((p.x - p.y) * 4.0 + loopAngle)) * ribbonHalo;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
