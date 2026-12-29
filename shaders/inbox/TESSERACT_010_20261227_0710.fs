/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 4D hypercube undergoing XW/YZ Clifford double rotation with stereographic projection, DMX edge chase, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uRotXW", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash11Tess(float x) {
    return fract(sin(x * 91.73 + 11.3) * 43758.5453);
}

float sdSegTess(vec2 p, vec2 a, vec2 b, out float uParam) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float denom = max(dot(ba, ba), 1e-6);
    uParam = clamp(dot(pa, ba) / denom, 0.0, 1.0);
    return length(pa - ba * uParam);
}

vec4 rotate4D(vec4 v, float angXW, float angYZ, float angXY) {
    float cxw = cos(angXW);
    float sxw = sin(angXW);
    v.xw = vec2(cxw * v.x - sxw * v.w, sxw * v.x + cxw * v.w);

    float cyz = cos(angYZ);
    float syz = sin(angYZ);
    v.yz = vec2(cyz * v.y - syz * v.z, syz * v.y + cyz * v.z);

    float cxy = cos(angXY);
    float sxy = sin(angXY);
    v.xy = vec2(cxy * v.x - sxy * v.y, sxy * v.x + cxy * v.y);
    return v;
}

vec2 project4Dto2D(vec4 p4, float scaleVal, out float wDepth) {
    float invW = 1.0 / max(2.85 - p4.w, 0.55);
    vec3 p3 = p4.xyz * invW;
    float invZ = 1.0 / max(3.15 - p3.z, 0.65);
    wDepth = clamp(invW * invZ * 4.2, 0.25, 1.35);
    return p3.xy * invZ * 2.1 * scaleVal;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * 2.0 + 0.5));
    float tAnim = loop8 * speedMul;

    float angXW = tAnim * max(0.5, floor(uRotXW + 0.5)) + med * 0.9;
    float angYZ = tAnim;
    float angXY = 0.38 * sin(tAnim);
    float dynScale = uScale * (1.0 + bass * 0.18);

    float px = max(fwidth(uv.x), 0.0022);
    float dmxStep = floor(fract(TIME * 0.125 * speedMul * 3.0) * 16.0) / 16.0;
    vec3 col = vec3(0.0);

    const int EDGES = 32;
    for (int i = 0; i < EDGES; i++) {
        int axis = i / 8;
        int rem = i - axis * 8;
        float b0 = (mod(float(rem), 2.0) < 0.5) ? -1.0 : 1.0;
        float b1 = (mod(floor(float(rem) * 0.5), 2.0) < 0.5) ? -1.0 : 1.0;
        float b2 = (floor(float(rem) * 0.25) < 0.5) ? -1.0 : 1.0;

        vec4 vA = vec4(0.0);
        vec4 vB = vec4(0.0);
        if (axis == 0) {
            vA = vec4(-1.0, b0, b1, b2);
            vB = vec4( 1.0, b0, b1, b2);
        } else if (axis == 1) {
            vA = vec4(b0, -1.0, b1, b2);
            vB = vec4(b0,  1.0, b1, b2);
        } else if (axis == 2) {
            vA = vec4(b0, b1, -1.0, b2);
            vB = vec4(b0, b1,  1.0, b2);
        } else {
            vA = vec4(b0, b1, b2, -1.0);
            vB = vec4(b0, b1, b2,  1.0);
        }

        float wA, wB;
        vec2 pA = project4Dto2D(rotate4D(vA, angXW, angYZ, angXY), dynScale, wA);
        vec2 pB = project4Dto2D(rotate4D(vB, angXW, angYZ, angXY), dynScale, wB);

        float uParam;
        float dEdge = sdSegTess(uv, pA, pB, uParam);
        float wMix = mix(wA, wB, uParam);

        float cellIdx = floor(uParam * 6.0);
        float cellFrac = fract(uParam * 6.0);
        float cellSeed = hash11Tess(float(i) * 7.0 + cellIdx);
        float chase = smoothstep(0.60, 0.98, cos((cellIdx / 6.0 - dmxStep + cellSeed * 0.2) * 6.2831853) * 0.5 + 0.5);
        float cellGap = smoothstep(0.08, 0.26, cellFrac) * (1.0 - smoothstep(0.74, 0.92, cellFrac));

        float core = exp(-pow(dEdge / (px * 2.1), 2.0));
        float halo = exp(-dEdge * 34.0) * 0.42;

        float vDist = min(length(uv - pA), length(uv - pB));
        float vertexHotspot = exp(-vDist * 42.0) * (0.28 + 0.95 * high);

        vec3 strutCol = mix(vec3(0.45, 0.16, 1.0), vec3(0.12, 0.88, 1.0), clamp(wMix, 0.0, 1.0));
        vec3 dmxTint = mix(strutCol, vec3(0.90, 0.98, 1.0), chase * cellGap);

        col += dmxTint * (core * (0.65 + 0.95 * chase * cellGap) + halo) * wMix;
        col += vec3(0.72, 0.95, 1.0) * vertexHotspot * wMix;
    }

    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.045, r);
    float guardRing = exp(-pow((r - (gap + 0.015)) * 85.0, 2.0)) * 0.35 * (0.6 + bass * 0.8);

    col = (col * safeMask + vec3(0.15, 0.78, 1.0) * guardRing * smoothstep(gap - 0.01, gap + 0.02, r)) * uGlow;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);

    gl_FragColor = vec4(col, alpha);
}
