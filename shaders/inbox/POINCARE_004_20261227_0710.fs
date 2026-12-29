/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hyperbolic Poincare disk tessellation via circle-inversion folding combined with hexagonal lattice folding, sparse cell pulses, and unit-disk rim fade on pitch-black background.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "uRimFade", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.65 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

vec2 invertCircle(vec2 p, vec2 c, float r2, inout float scaleAcc) {
    vec2 d = p - c;
    float d2 = max(dot(d, d), 1e-5);
    if (d2 < r2) {
        float k = r2 / d2;
        scaleAcc *= k;
        return c + d * k;
    }
    return p;
}

float hexLatticeDist(vec2 p, out float cellSeed) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = floor(p - gv + 0.5);
    cellSeed = hash21(id);
    float hexD = max(abs(gv.x), dot(abs(gv), normalize(r)));
    return abs(0.5 - hexD);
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
    float drift = t8 + TIME * uSpeed * 0.35;
    float entropy = fract(sin(dot(RENDERSIZE.xy, vec2(19.13, 73.71))) * 43758.5453);

    float diskR = length(uv);
    float diskScale = 0.88 * uScale * (1.0 + 0.08 * bass);
    vec2 z = uv / max(diskScale, 1e-4);

    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.05, diskR);
    float unitMask = 1.0 - smoothstep(1.0 - uRimFade, 1.0, length(z));

    vec2 mobiusShift = 0.18 * vec2(cos(drift + med), sin(drift - med));
    float z2 = max(dot(z, z), 1e-5);
    z = (z + mobiusShift) / max(1.0 + dot(z, mobiusShift), 0.25);

    float symOrder = 5.0 + floor(entropy * 3.0);
    float cAng = PI / symOrder;
    vec2 nDir = vec2(sin(cAng), -cos(cAng));
    float cDist = 1.24 + 0.08 * cos(t8);
    float invR2 = max(cDist * cDist - 1.0, 0.18);
    vec2 invCenter = vec2(cDist, 0.0);

    float scaleAcc = 1.0;
    const int FOLD_ITER = 20;
    for (int i = 0; i < FOLD_ITER; i++) {
        z.x = abs(z.x);
        float dLine = dot(z, nDir);
        if (dLine < 0.0) {
            z -= 2.0 * dLine * nDir;
        }
        z = invertCircle(z, invCenter, invR2, scaleAcc);
    }

    float geoArc = abs(length(z - invCenter) - sqrt(invR2)) / max(scaleAcc, 1.0);
    float cellSeed;
    float hexEdge = hexLatticeDist(z * 2.4, cellSeed) / max(scaleAcc, 1.0);

    float aa = max(fwidth(geoArc) + fwidth(hexEdge), 0.0015);
    float lw = uLineWidth * 0.45;

    float geoLine = 1.0 - smoothstep(lw * 0.25, lw + aa, geoArc);
    float hexLine = (1.0 - smoothstep(lw * 0.2, lw * 0.8 + aa, hexEdge)) * step(0.32, cellSeed);

    float diagWave = 0.5 + 0.5 * cos((uv.x + uv.y) * 9.0 - t8 * 2.0 - med * 3.0);
    float pulse = pow(diagWave, 2.2);
    float rimShimmer = exp(-abs(length(uv / max(diskScale, 1e-4)) - (1.0 - uRimFade * 0.5)) * 28.0) * (0.35 + 1.1 * high);

    vec3 cCyan = vec3(0.10, 0.85, 0.95);
    vec3 cViolet = vec3(0.48, 0.24, 0.96);
    vec3 cGold = vec3(1.0, 0.82, 0.42);

    vec3 colGeo = mix(cCyan, cViolet, clamp(length(z) * 0.7, 0.0, 1.0)) * geoLine * (0.7 + uGlow * 0.8);
    vec3 colHex = mix(cViolet, cGold, pulse) * hexLine * (0.55 + 0.75 * pulse);
    vec3 colRim = mix(cCyan, cGold, 0.5 + 0.5 * high) * rimShimmer;

    vec3 col = (colGeo + colHex + colRim) * (1.0 + 0.4 * high + 0.3 * bass) * safeMask * unitMask;
    col = (1.0 - exp(-col * 1.3));

    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
