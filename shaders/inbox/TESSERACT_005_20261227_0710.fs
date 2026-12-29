/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "4D hypercube tesseract with Clifford double rotation, hex-lattice aura, and center logo safe zone [Layer3 / Blend: Add or Screen]",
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

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec4 rotate4D(vec4 v, float aXW, float aYZ, float aXY) {
    float c1 = cos(aXW);
    float s1 = sin(aXW);
    vec4 r1 = vec4(v.x * c1 - v.w * s1, v.y, v.z, v.x * s1 + v.w * c1);

    float c2 = cos(aYZ);
    float s2 = sin(aYZ);
    vec4 r2 = vec4(r1.x, r1.y * c2 - r1.z * s2, r1.y * s2 + r1.z * c2, r1.w);

    float c3 = cos(aXY);
    float s3 = sin(aXY);
    return vec4(r2.x * c3 - r2.y * s3, r2.x * s3 + r2.y * c3, r2.z, r2.w);
}

vec2 project4Dto2D(vec4 v, out float wDepth) {
    float stereo4D = 2.15 / max(2.25 - v.w, 0.45);
    vec3 p3 = v.xyz * stereo4D;
    float persp3D = 2.35 / max(2.65 - p3.z, 0.55);
    wDepth = clamp((v.w + 1.5) * 0.35, 0.15, 1.0);
    return p3.xy * persp3D;
}

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

float triLatticeField(vec2 p, float phaseWave) {
    vec2 q = p * 6.0;
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(q, r) - h;
    vec2 b = mod(q - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = floor((q - gv) / h + 0.5);
    float hexBorder = abs(0.5 - max(abs(gv.x), dot(abs(gv), normalize(r))));
    float aa = max(fwidth(hexBorder), 0.004);
    float lineMask = smoothstep(0.035 + aa, 0.002, hexBorder);
    float sparse = step(0.58, hash21(id));
    float diag = 0.5 + 0.5 * sin((p.x - p.y) * 5.0 + phaseWave);
    return lineMask * sparse * (0.3 + 0.7 * diag);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float safeGap = clamp(uCenterGap, 0.35, 0.75);
    float rDist = length(uv);
    float centerMask = smoothstep(safeGap - 0.03, safeGap + 0.06, rDist);

    float cyc = TIME * (TAU / 8.0);
    float aXW = cyc * (0.5 + uRotXW * 0.5) + uSpeed * 0.45 * sin(cyc) + mid * 1.25;
    float aYZ = cyc * (0.5 + uSpeed * 0.35);
    float aXY = cyc * 0.25 + 0.25 * cos(cyc);

    float hyperScale = uScale * (0.42 + bass * 0.14);
    vec2 p = uv / max(hyperScale, 0.2);

    vec3 col = vec3(0.0);
    float minEdgeDist = 10.0;
    float diagWave = 0.5 + 0.5 * sin((uv.x + uv.y) * 5.2 - cyc * 2.0);
    float lat = triLatticeField(uv, cyc * 2.0);

    for (int e = 0; e < EDGES; e++) {
        int axis = e / 8;
        int c = e - axis * 8;
        float b0 = (mod(float(c), 2.0) < 0.5) ? -1.0 : 1.0;
        float b1 = (mod(floor(float(c) * 0.5), 2.0) < 0.5) ? -1.0 : 1.0;
        float b2 = (mod(floor(float(c) * 0.25), 2.0) < 0.5) ? -1.0 : 1.0;

        vec4 vA = vec4(b0, b1, b2, -1.0);
        vec4 vB = vec4(b0, b1, b2, 1.0);
        if (axis == 0) {
            vA = vec4(-1.0, b0, b1, b2);
            vB = vec4(1.0, b0, b1, b2);
        } else if (axis == 1) {
            vA = vec4(b0, -1.0, b1, b2);
            vB = vec4(b0, 1.0, b1, b2);
        } else if (axis == 2) {
            vA = vec4(b0, b1, -1.0, b2);
            vB = vec4(b0, b1, 1.0, b2);
        }

        float wA, wB;
        vec2 pA = project4Dto2D(rotate4D(vA, aXW, aYZ, aXY), wA);
        vec2 pB = project4Dto2D(rotate4D(vB, aXW, aYZ, aXY), wB);

        float dEdge = sdSegment(p, pA, pB);
        minEdgeDist = min(minEdgeDist, dEdge);
        float aa = max(fwidth(dEdge), 0.003);
        float wire = smoothstep(0.022 + aa, 0.001, dEdge) + exp(-dEdge * 44.0) * 0.35 * uGlow;

        float dVert = min(length(p - pA), length(p - pB));
        float hotspot = exp(-dVert * 28.0) * (0.4 + high * 1.4);

        vec3 cDepth = mix(vec3(0.14, 0.45, 1.0), vec3(0.92, 0.24, 0.88), 0.5 * (wA + wB));
        vec3 cHighlight = mix(vec3(0.20, 0.95, 0.92), vec3(1.0, 0.82, 0.42), diagWave);

        col += cDepth * wire * (0.55 + 0.45 * diagWave + bass * 0.5);
        col += cHighlight * hotspot * 0.55;
    }

    col += mix(vec3(0.10, 0.72, 0.98), vec3(0.75, 0.25, 0.98), diagWave) * lat * exp(-minEdgeDist * 2.4) * (0.5 + uGlow * 0.5);
    col *= centerMask * smoothstep(1.25, 0.65, rDist);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
