/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Nested 3D icosahedron and counter-rotating octahedron laser projection with DMX edge pixel chase and diamond vertex flares.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uRotSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uVertexFlare", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11Poly(float n) {
    return fract(sin(n * 113.1 + 7.7) * 43758.5453);
}

float sdSegPoly(vec2 p, vec2 a, vec2 b, out float tSeg) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    tSeg = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
    return length(pa - ba * tSeg);
}

vec3 rot3DPoly(vec3 p, float rx, float ry) {
    float cy = cos(ry);
    float sy = sin(ry);
    p.xz = vec2(cy * p.x + sy * p.z, -sy * p.x + cy * p.z);
    float cx = cos(rx);
    float sx = sin(rx);
    p.yz = vec2(cx * p.y - sx * p.z, sx * p.y + cx * p.z);
    return p;
}

vec2 projPoly(vec3 p, float scaleVal, out float depthAtten) {
    float invZ = 1.0 / max(3.2 - p.z, 0.7);
    depthAtten = clamp(invZ * 2.4, 0.3, 1.3);
    return p.xy * invZ * 1.15 * scaleVal;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * uRotSpeed * 1.5 + 0.5));
    float tAnim = loop8 * speedMul;

    float px = max(fwidth(uv.x), 0.0020) * uLineWidth;
    float dmxStep = floor(fract(TIME * 0.125 * speedMul * 3.0) * 16.0) / 16.0;
    float phi = 1.61803398875;
    float icoNorm = 1.0 / sqrt(1.0 + phi * phi);

    vec3 col = vec3(0.0);

    for (int i = 0; i < 30; i++) {
        vec3 vA = vec3(0.0);
        vec3 vB = vec3(0.0);

        if (i < 6) {
            int g = i / 2;
            float s2 = (mod(float(i), 2.0) < 0.5) ? -1.0 : 1.0;
            if (g == 0) {
                vA = vec3(0.0, -1.0, s2 * phi);
                vB = vec3(0.0,  1.0, s2 * phi);
            } else if (g == 1) {
                vA = vec3(s2 * phi, 0.0, -1.0);
                vB = vec3(s2 * phi, 0.0,  1.0);
            } else {
                vA = vec3(-1.0, s2 * phi, 0.0);
                vB = vec3( 1.0, s2 * phi, 0.0);
            }
        } else {
            int k = i - 6;
            int pair = k / 8;
            int bits = k - pair * 8;
            float s1 = (mod(float(bits), 2.0) < 0.5) ? -1.0 : 1.0;
            float s2 = (mod(floor(float(bits) * 0.5), 2.0) < 0.5) ? -1.0 : 1.0;
            float s3 = (floor(float(bits) * 0.25) < 0.5) ? -1.0 : 1.0;

            if (pair == 0) {
                vA = vec3(0.0, s1, s2 * phi);
                vB = vec3(s3 * phi, 0.0, s2);
            } else if (pair == 1) {
                vA = vec3(s2 * phi, 0.0, s1);
                vB = vec3(s2, s3 * phi, 0.0);
            } else {
                vA = vec3(s1, s2 * phi, 0.0);
                vB = vec3(0.0, s2, s3 * phi);
            }
        }

        float dA, dB;
        vec2 pA = projPoly(rot3DPoly(vA * icoNorm, tAnim * 0.5 + 0.35, tAnim + midBand * 0.5), uScale, dA);
        vec2 pB = projPoly(rot3DPoly(vB * icoNorm, tAnim * 0.5 + 0.35, tAnim + midBand * 0.5), uScale, dB);

        float tSeg;
        float dist = sdSegPoly(uv, pA, pB, tSeg);
        float dAtten = mix(dA, dB, tSeg);

        float cellIdx = floor(tSeg * 5.0);
        float cellFrac = fract(tSeg * 5.0);
        float seed = hash11Poly(float(i) * 5.0 + cellIdx);
        float dmxGate = smoothstep(0.58, 0.98, cos((cellIdx / 5.0 - dmxStep + seed * 0.25) * 6.2831853) * 0.5 + 0.5);
        float cellMask = smoothstep(0.06, 0.25, cellFrac) * (1.0 - smoothstep(0.75, 0.94, cellFrac));

        float core = exp(-pow(dist / (px * 1.9), 2.0));
        float halo = exp(-dist * 36.0) * 0.38;

        vec2 dv = min(abs(uv - pA), abs(uv - pB));
        float diamond = exp(-(dv.x + dv.y) * 58.0) * uVertexFlare * (0.28 + 1.15 * lowBand);

        vec3 icoCol = mix(vec3(0.08, 0.85, 1.0), vec3(0.88, 0.98, 1.0), dmxGate * cellMask);
        col += icoCol * (core * (0.7 + 0.9 * dmxGate * cellMask) + halo) * dAtten;
        col += vec3(0.82, 0.96, 1.0) * diamond * dAtten;
    }

    for (int j = 0; j < 12; j++) {
        int plane = j / 4;
        int idx = j - plane * 4;
        float sa = (mod(float(idx), 2.0) < 0.5) ? -1.0 : 1.0;
        float sb = (floor(float(idx) * 0.5) < 0.5) ? -1.0 : 1.0;
        vec3 oA = vec3(0.0);
        vec3 oB = vec3(0.0);
        if (plane == 0) {
            oA = vec3(sa, 0.0, 0.0);
            oB = vec3(0.0, sb, 0.0);
        } else if (plane == 1) {
            oA = vec3(0.0, sa, 0.0);
            oB = vec3(0.0, 0.0, sb);
        } else {
            oA = vec3(0.0, 0.0, sa);
            oB = vec3(sb, 0.0, 0.0);
        }

        float odA, odB;
        float innerRot = -tAnim * (1.0 + lowBand * 0.65);
        vec2 opA = projPoly(rot3DPoly(oA * 0.52, -tAnim * 0.5, innerRot), uScale, odA);
        vec2 opB = projPoly(rot3DPoly(oB * 0.52, -tAnim * 0.5, innerRot), uScale, odB);

        float otSeg;
        float oDist = sdSegPoly(uv, opA, opB, otSeg);
        float oCore = exp(-pow(oDist / (px * 1.7), 2.0));
        float oHalo = exp(-oDist * 40.0) * 0.35;
        vec3 octCol = mix(vec3(0.75, 0.22, 1.0), vec3(1.0, 0.55, 0.92), highBand);
        col += octCol * (oCore + oHalo) * mix(odA, odB, otSeg);
    }

    float rOrbit = length(uv);
    float orbitAng = fract(atan(uv.y, uv.x) / 6.2831853 + 0.5);
    float orbitCell = floor(orbitAng * 48.0);
    float orbitChase = smoothstep(0.65, 0.99, cos((orbitCell / 48.0 + dmxStep) * 6.2831853) * 0.5 + 0.5);
    float orbitRing = exp(-pow((rOrbit - 0.44 * uScale) * 110.0, 2.0)) * (0.35 + 0.85 * orbitChase);
    col += vec3(0.16, 0.92, 0.96) * orbitRing * (0.6 + highBand * 0.7);

    col *= uGlow;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }

    gl_FragColor = vec4(col, alpha);
}
