/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "MOBIUSRIB [Layer3 / Blend: Add or Screen] - 3D-projected Mobius strip topological light ribbon with multi-octave trigonometric domain warping, gradient-normalized iso-contour filaments, and harmonic breathing.",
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

vec2 mobiusTrigWarp(vec2 p, float phase, float twistAmt) {
    vec2 w = p;
    float amp = 0.045;
    for (int oct = 0; oct < 3; oct++) {
        float freq = 2.4 * pow(1.85, float(oct));
        float ph = phase * float(oct + 1) + twistAmt * 0.6;
        w += amp * vec2(
            sin(w.y * freq + ph) * cos(w.x * freq * 0.7 - ph * 0.5),
            cos(w.x * freq - ph) * sin(w.y * freq * 0.7 + ph * 0.5)
        );
        amp *= 0.52;
    }
    return w;
}

float mobiusIsoField(vec2 p, float phase, float twistAmt, float breath) {
    vec2 w = mobiusTrigWarp(p, phase, twistAmt);
    float r = length(w);
    float a = atan(w.y, w.x);
    float ring = (r - 0.34 * breath);
    float f = sin(a * (1.5 + 0.5 * floor(twistAmt + 0.5)) + phase + r * 6.0) * 0.14;
    return ring + f;
}

vec3 evalMobius3D(float theta, float v, float halfTwists, float majorR, float widthR) {
    float phi = theta * 0.5 * halfTwists;
    float r = majorR + v * widthR * cos(phi);
    return vec3(
        r * cos(theta),
        r * sin(theta),
        v * widthR * sin(phi)
    );
}

vec3 rotateMobiusCamera(vec3 p, float rx, float ry, float rz) {
    float cx = cos(rx), sx = sin(rx);
    float cy = cos(ry), sy = sin(ry);
    float cz = cos(rz), sz = sin(rz);
    p.yz = mat2(cx, -sx, sx, cx) * p.yz;
    p.xz = mat2(cy, -sy, sy, cy) * p.xz;
    p.xy = mat2(cz, -sz, sz, cz) * p.xy;
    return p;
}

vec3 projectMobius(vec3 p, float camDist) {
    float z = camDist - p.z;
    float invZ = 1.0 / max(z, 0.25);
    return vec3(p.xy * invZ * 1.45, invZ);
}

float segDist2D(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec3 ribbonSpectrum(float t) {
    vec3 c1 = vec3(0.08, 0.85, 1.0);
    vec3 c2 = vec3(0.62, 0.22, 1.0);
    vec3 c3 = vec3(1.0, 0.42, 0.72);
    float s = fract(t);
    vec3 m1 = mix(c1, c2, smoothstep(0.0, 0.5, s));
    return mix(m1, c3, smoothstep(0.5, 1.0, s));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float breath = 1.0 + 0.085 * sin(tau8 * 2.0) + 0.06 * bass;
    float twistCount = max(1.0, floor(uTwist + 0.5)) * 2.0 - 1.0;
    float dynTwist = twistCount + 0.35 * sin(tau8 + med * 2.0);
    float majorR = 0.36 * uScale * breath;
    float widthR = (uRibbonWidth + 0.07 * bass) * uScale;

    float rotX = 0.65 + 0.45 * sin(tau8 * max(0.5, uSpeed));
    float rotY = tau8 * (0.5 + 0.5 * floor(uSpeed * 2.0 + 0.5)) + med * 0.8;
    float rotZ = 0.35 * cos(tau8);

    vec2 pScaled = uv / max(uScale, 0.25);
    float aa = max(fwidth(length(uv)), 0.0012);

    vec3 col = vec3(0.0);
    float dTheta = (2.0 * TAU) / float(SAMPLES);

    for (int i = 0; i < SAMPLES; i++) {
        float th0 = float(i) * dTheta;
        float th1 = float(i + 1) * dTheta;

        vec3 wA0 = evalMobius3D(th0, 1.0, dynTwist, majorR, widthR);
        vec3 wA1 = evalMobius3D(th1, 1.0, dynTwist, majorR, widthR);
        vec3 wB0 = evalMobius3D(th0, -1.0, dynTwist, majorR, widthR);

        vec3 pA0 = projectMobius(rotateMobiusCamera(wA0, rotX, rotY, rotZ), 2.15);
        vec3 pA1 = projectMobius(rotateMobiusCamera(wA1, rotX, rotY, rotZ), 2.15);
        vec3 pB0 = projectMobius(rotateMobiusCamera(wB0, rotX, rotY, rotZ), 2.15);

        float dRail = segDist2D(uv, pA0.xy, pA1.xy);
        float dRib = segDist2D(uv, pA0.xy, pB0.xy);

        float depthRail = clamp(0.5 * (pA0.z + pA1.z) * 1.4, 0.25, 1.6);
        float depthRib = clamp(0.5 * (pA0.z + pB0.z) * 1.3, 0.2, 1.4);

        float pulse = 0.45 + 0.55 * pow(0.5 + 0.5 * sin(th0 * 2.0 - tau8 * 3.0), 4.0);
        float railCore = smoothstep(0.006 + aa, 0.001, dRail);
        float railGlow = exp(-dRail * (36.0 - 10.0 * clamp(uGlow, 0.0, 1.5))) * uGlow;
        float ribCore = smoothstep(0.004 + aa, 0.0008, dRib) * 0.55;
        float ribGlow = exp(-dRib * 52.0) * 0.42 * uGlow;

        vec3 segCol = ribbonSpectrum(th0 / (2.0 * TAU) + t8);
        vec3 glintCol = mix(segCol, vec3(0.95, 0.98, 1.0), 0.55 + 0.45 * high);

        col += glintCol * (railCore * 1.35 + railGlow * (0.45 + pulse * 0.85)) * depthRail;
        col += segCol * (ribCore + ribGlow * pulse) * depthRib * 0.65;
    }

    float isoEps = 0.003;
    float isoC = mobiusIsoField(pScaled, tau8 * max(0.5, uSpeed), dynTwist, breath);
    float isoX = mobiusIsoField(pScaled + vec2(isoEps, 0.0), tau8 * max(0.5, uSpeed), dynTwist, breath);
    float isoY = mobiusIsoField(pScaled + vec2(0.0, isoEps), tau8 * max(0.5, uSpeed), dynTwist, breath);
    vec2 isoGrad = vec2(isoX - isoC, isoY - isoC) / isoEps;
    float isoNorm = abs(isoC) / max(length(isoGrad), 0.0001);
    float isoRing = exp(-isoNorm * 38.0) * smoothstep(0.58, 0.14, abs(length(pScaled) - 0.36 * breath));
    vec3 isoCol = ribbonSpectrum(atan(pScaled.y, pScaled.x) / TAU + t8 * 2.0);
    col += isoCol * isoRing * (0.28 + 0.55 * high + 0.35 * bass) * uGlow;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
