/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "TESSERACT [Layer3 / Blend: Add or Screen] - 4D hypercube Clifford double rotation projected stereographically around a dark center logo-safe zone with trig-warped iso-contour filaments.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int EDGES = 32;

vec4 rotateClifford4D(vec4 v, float angXW, float angYZ, float angXZ) {
    float cxw = cos(angXW), sxw = sin(angXW);
    float cyz = cos(angYZ), syz = sin(angYZ);
    float cxz = cos(angXZ), sxz = sin(angXZ);

    vec2 xw = mat2(cxw, -sxw, sxw, cxw) * vec2(v.x, v.w);
    v.x = xw.x;
    v.w = xw.y;

    vec2 yz = mat2(cyz, -syz, syz, cyz) * vec2(v.y, v.z);
    v.y = yz.x;
    v.z = yz.y;

    vec2 xz = mat2(cxz, -sxz, sxz, cxz) * vec2(v.x, v.z);
    v.x = xz.x;
    v.z = xz.y;
    return v;
}

vec4 stereoProject4Dto2D(vec4 p4, float scaleVal) {
    float wDen = max(2.4 - p4.w, 0.45);
    vec3 p3 = p4.xyz / wDen;
    float zDen = max(2.8 - p3.z, 0.55);
    vec2 p2 = (p3.xy / zDen) * scaleVal * 1.65;
    float depthCode = clamp((p4.w + 1.5) * 0.33, 0.0, 1.0);
    return vec4(p2, p3.z, depthCode);
}

float hyperSegDist(vec2 p, vec2 a, vec2 b, out float segT) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    segT = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * segT);
}

vec2 hyperDomainWarp(vec2 p, float phase) {
    vec2 q = p;
    for (int oct = 0; oct < 3; oct++) {
        float k = 3.2 * pow(1.75, float(oct));
        float ph = phase * float(oct + 1);
        q += (0.032 / pow(1.9, float(oct))) * vec2(
            sin(q.y * k + ph),
            cos(q.x * k - ph * 0.8)
        );
    }
    return q;
}

float hyperIsoPotential(vec2 p, float phase, float breath, float gap) {
    vec2 w = hyperDomainWarp(p, phase);
    float r = length(w);
    float a = atan(w.y, w.x);
    float boxMetric = max(abs(w.x), abs(w.y));
    float shell = mix(r, boxMetric, 0.45) - (gap + 0.12) * breath;
    return shell + 0.06 * cos(a * 4.0 + phase * 2.0);
}

vec3 tesseractPalette(float wCode, float pulse) {
    vec3 deepCyan = vec3(0.05, 0.88, 1.0);
    vec3 royalViolet = vec3(0.55, 0.25, 1.0);
    vec3 hotCoral = vec3(1.0, 0.38, 0.68);
    vec3 grad = mix(royalViolet, deepCyan, smoothstep(0.15, 0.85, wCode));
    return mix(grad, hotCoral, clamp(pulse * 0.55, 0.0, 1.0));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float breath = 1.0 + 0.07 * sin(tau8 * 2.0);
    float scalePulse = uScale * breath * (1.0 + 0.14 * bass);
    float rateMult = max(0.25, uSpeed);
    float angXW = tau8 * uRotXW * rateMult + med * 1.1;
    float angYZ = tau8 * (0.5 + 0.5 * floor(uSpeed * 2.0 + 0.5));
    float angXZ = 0.42 * sin(tau8);

    float aa = max(fwidth(length(uv)), 0.0012);
    vec3 col = vec3(0.0);

    for (int i = 0; i < EDGES; i++) {
        float fi = float(i);
        float axis = floor(fi / 8.0);
        float rem = fi - axis * 8.0;
        float b0 = floor(mod(rem, 2.0)) * 2.0 - 1.0;
        float b1 = floor(mod(floor(rem * 0.5), 2.0)) * 2.0 - 1.0;
        float b2 = floor(mod(floor(rem * 0.25), 2.0)) * 2.0 - 1.0;

        vec4 vA = vec4(0.0);
        vec4 vB = vec4(0.0);
        if (axis < 0.5) {
            vA = vec4(-1.0, b0, b1, b2);
            vB = vec4(1.0, b0, b1, b2);
        } else if (axis < 1.5) {
            vA = vec4(b0, -1.0, b1, b2);
            vB = vec4(b0, 1.0, b1, b2);
        } else if (axis < 2.5) {
            vA = vec4(b0, b1, -1.0, b2);
            vB = vec4(b0, b1, 1.0, b2);
        } else {
            vA = vec4(b0, b1, b2, -1.0);
            vB = vec4(b0, b1, b2, 1.0);
        }

        vec4 rA = rotateClifford4D(vA, angXW, angYZ, angXZ);
        vec4 rB = rotateClifford4D(vB, angXW, angYZ, angXZ);
        vec4 pA = stereoProject4Dto2D(rA, scalePulse);
        vec4 pB = stereoProject4Dto2D(rB, scalePulse);

        float segT = 0.0;
        float dEdge = hyperSegDist(uv, pA.xy, pB.xy, segT);
        float wMid = mix(pA.w, pB.w, segT);
        float depthAtt = clamp(0.45 + 0.65 * wMid, 0.25, 1.25);

        float lineSharp = smoothstep(0.0055 + aa, 0.0009, dEdge);
        float lineHalo = exp(-dEdge * (42.0 - 14.0 * clamp(uGlow, 0.0, 1.5))) * uGlow * 0.55;

        float dVert = min(length(uv - pA.xy), length(uv - pB.xy));
        float dwellHotspot = exp(-dVert * 58.0) * (0.55 + 1.25 * high);

        float edgePulse = pow(0.5 + 0.5 * sin(fi * 0.4 + tau8 * 2.0), 3.0);
        vec3 edgeCol = tesseractPalette(wMid, edgePulse);
        vec3 nodeCol = mix(edgeCol, vec3(1.0, 0.98, 0.95), 0.72);

        col += edgeCol * (lineSharp + lineHalo) * depthAtt * 0.55;
        col += nodeCol * dwellHotspot * depthAtt * 0.45;
    }

    float safeR = max(uCenterGap, 0.35);
    float eps = 0.0025;
    float isoC = hyperIsoPotential(uv, tau8 * rateMult, breath, safeR);
    float isoX = hyperIsoPotential(uv + vec2(eps, 0.0), tau8 * rateMult, breath, safeR);
    float isoY = hyperIsoPotential(uv + vec2(0.0, eps), tau8 * rateMult, breath, safeR);
    float isoDist = abs(isoC) / max(length(vec2(isoX - isoC, isoY - isoC) / eps), 0.0001);
    float isoFilament = exp(-isoDist * 45.0) * smoothstep(0.75, 0.35, length(uv));
    col += vec3(0.22, 0.78, 1.0) * isoFilament * (0.28 + 0.55 * med) * uGlow;

    float centerMask = smoothstep(safeR * 0.86, safeR + 0.14, length(uv));
    col *= centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
