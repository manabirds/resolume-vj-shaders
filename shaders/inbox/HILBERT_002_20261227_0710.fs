/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Continuous Hilbert space-filling fractal curve with 2.5D analytical SDF normals, orbiting 3D point light, Fresnel rims, and traveling pulses [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 5.0 },
    { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.1 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hilbertXY2D(vec2 p, int order) {
    float d = 0.0;
    const int MAX_ORD = 5;
    for (int i = 0; i < MAX_ORD; i++) {
        if (i >= order) break;
        float s = pow(2.0, float(order - 1 - i));
        float rx = step(0.5, mod(floor(p.x / s), 2.0));
        float ry = step(0.5, mod(floor(p.y / s), 2.0));
        float quad = (rx < 0.5) ? ry : (3.0 - ry);
        d += s * s * quad;
        p = mod(p, s);
        if (ry < 0.5) {
            if (rx > 0.5) {
                p = vec2(s - 1.0 - p.x, s - 1.0 - p.y);
            }
            p = vec2(p.y, p.x);
        }
    }
    return d;
}

vec2 hilbertD2XY(float d, int order) {
    vec2 p = vec2(0.0);
    float t = floor(d + 0.5);
    const int MAX_ORD = 5;
    for (int i = 0; i < MAX_ORD; i++) {
        if (i >= order) break;
        float s = pow(2.0, float(i));
        float q = mod(t, 4.0);
        float rx = step(1.5, q);
        float ry = (q > 0.5 && q < 2.5) ? 1.0 : 0.0;
        if (ry < 0.5) {
            if (rx > 0.5) {
                p = vec2(s - 1.0 - p.x, s - 1.0 - p.y);
            }
            p = vec2(p.y, p.x);
        }
        p += vec2(s * rx, s * ry);
        t = floor(t / 4.0);
    }
    return p;
}

vec2 segClosestVec(vec2 p, vec2 a, vec2 b, out float segT) {
    vec2 ba = b - a;
    float denom = max(dot(ba, ba), 1e-6);
    segT = clamp(dot(p - a, ba) / denom, 0.0, 1.0);
    return p - (a + ba * segT);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopT = fract(TIME / 8.0);
    float loopPhase = loopT * 6.28318530718 * cyc;

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float med  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    int order = int(clamp(floor(uOrder + 0.5), 3.0, 5.0));
    float gridN = pow(2.0, float(order));
    float maxIdx = gridN * gridN - 1.0;

    vec2 boxUV = uv * uScale + 0.5;
    float inBox = step(0.0, boxUV.x) * step(boxUV.x, 1.0) * step(0.0, boxUV.y) * step(boxUV.y, 1.0);
    vec2 gPos = clamp(boxUV, 0.0, 0.9999) * gridN - 0.5;
    vec2 cell = clamp(floor(gPos + 0.5), vec2(0.0), vec2(gridN - 1.0));

    float idx = hilbertXY2D(cell, order);
    vec2 pPrev = hilbertD2XY(max(idx - 1.0, 0.0), order);
    vec2 pCurr = hilbertD2XY(idx, order);
    vec2 pNext = hilbertD2XY(min(idx + 1.0, maxIdx), order);

    float t0 = 0.0;
    float t1 = 0.0;
    vec2 v0 = segClosestVec(gPos, 0.5 * (pPrev + pCurr), pCurr, t0);
    vec2 v1 = segClosestVec(gPos, pCurr, 0.5 * (pCurr + pNext), t1);

    float d0 = length(v0);
    float d1 = length(v1);
    vec2 dp = (d0 < d1) ? v0 : v1;
    float localOffset = (d0 < d1) ? (-0.5 + 0.5 * t0) : (0.5 * t1);
    float dNorm = clamp((idx + localOffset) / max(maxIdx, 1.0), 0.0, 1.0);

    float distCell = min(d0, d1);
    float dist = distCell / gridN;
    float tubeR = uLineWidth * (0.45 + 0.18 * bass);
    float fw = max(fwidth(dist), 0.001);
    float core = (1.0 - smoothstep(tubeR, tubeR + fw * 1.6, dist)) * inBox;
    float halo = exp(-dist / max(tubeR * 1.8, 0.005)) * 0.45 * inBox;

    vec2 nXY = dp / max(tubeR * gridN, 1e-4);
    float nZ = sqrt(max(1.0 - clamp(dot(nXY, nXY), 0.0, 0.96), 0.04));
    vec3 N = normalize(vec3(nXY, nZ));
    vec3 lightPos = vec3(cos(loopPhase) * 0.75, sin(loopPhase) * 0.75, 0.72 + 0.25 * med);
    vec3 L = normalize(lightPos - vec3(uv, 0.0));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);

    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 40.0);
    float fresnel = pow(1.0 - max(dot(N, V), 0.0), 3.0);

    float pulsePhase = fract(dNorm * uPulseCount - loopT * cyc);
    float pulse = pow(smoothstep(0.65, 1.0, pulsePhase), 2.2) + exp(-abs(pulsePhase - 0.92) * 18.0);
    pulse *= (0.75 + 1.35 * bass);

    vec3 indigo = vec3(0.12, 0.14, 0.72);
    vec3 cyan   = vec3(0.08, 0.88, 1.0);
    vec3 ice    = vec3(0.92, 0.98, 1.0);
    vec3 baseCol = mix(indigo, cyan, 0.4 + 0.6 * diff);
    vec3 col = baseCol * (core + halo * uGlow);
    col += cyan * fresnel * core * (0.8 + 0.7 * high);
    col += ice * (spec * core * 1.4 + pulse * (core * 1.3 + halo * 0.6));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
