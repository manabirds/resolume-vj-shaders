/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Apollonian gasket circle-inversion fractal with hexagonal triangular lattice folding, cell-hash sparsity, and a sweeping diagonal luminous phase wave","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.4,"MIN":0.0,"MAX":2.5},{"NAME":"uScale","TYPE":"float","DEFAULT":1.2,"MIN":0.5,"MAX":3.0},{"NAME":"uFoldOffset","TYPE":"float","DEFAULT":0.0,"MIN":-0.5,"MAX":0.5},{"NAME":"uGlow","TYPE":"float","DEFAULT":0.015,"MIN":0.004,"MAX":0.04},{"NAME":"uAudioLow","TYPE":"float","DEFAULT":0.0,"MIN":0.0,"MAX":1.0},{"NAME":"uAlphaMode","TYPE":"bool","DEFAULT":true}]}*/
float apolloCellHash(vec2 c) {
    vec3 p3 = fract(vec3(c.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

vec2 triLatticeFold(vec2 p, out vec2 cellId) {
    vec2 k = vec2(1.0, 1.7320508);
    vec2 h = k * 0.5;
    vec2 a = mod(p, k) - h;
    vec2 b = mod(p - h, k) - h;
    bool pickA = dot(a, a) < dot(b, b);
    vec2 gv = pickA ? a : b;
    cellId = floor((p - gv) / h + 0.5);
    return gv;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lowPulse = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float tau8 = TIME * 0.78539816339;
    float animT = TIME * uSpeed;

    vec2 latticeId = vec2(0.0);
    vec2 foldedTri = triLatticeFold(uv * 2.2, latticeId);
    float cellRand = apolloCellHash(latticeId);
    float sparsity = smoothstep(0.15, 0.55, cellRand);

    float diagCoord = (uv.x + uv.y) * 4.2 - animT * 1.5707963;
    float diagWave = pow(0.5 + 0.5 * sin(diagCoord), 3.0);

    vec2 p = mix(uv, foldedTri * 1.35, 0.35) * uScale * (1.0 - 0.18 * lowPulse);
    float s = 1.0;
    float minRing = 1e4;
    float accumRing = 0.0;

    for (int i = 0; i < 8; i++) {
        float fi = float(i);
        p = abs(p - floor(p + 0.5)) - 0.5 * (0.25 + 0.35 * uFoldOffset);
        float r2 = max(dot(p, p), 0.0001);
        float invK = (1.12 + 0.08 * sin(tau8 + fi * 0.4) + 0.22 * lowPulse) / r2;
        p *= invK;
        s *= invK;

        float ringD = abs(length(p) - 0.85) / max(s, 1.0);
        float fw = max(fwidth(ringD), 0.0006);
        float aaRing = 1.0 - smoothstep(uGlow * 0.25, uGlow + fw * 1.4, ringD);
        float glowRing = exp(-ringD / max(uGlow, 0.004));
        minRing = min(minRing, ringD);
        accumRing += (aaRing * 0.65 + glowRing * 0.42) * exp(-fi * 0.16);
    }

    vec3 cyanTone = vec3(0.08, 0.88, 1.0);
    vec3 goldTone = vec3(1.0, 0.78, 0.26);
    vec3 whiteCore = vec3(0.95, 0.99, 1.0);

    float waveBoost = 0.45 + 0.85 * diagWave + 1.35 * lowPulse;
    vec3 col = mix(cyanTone, goldTone, 0.5 + 0.5 * sin(diagCoord * 0.5 + cellRand * 6.283))
             * accumRing * (0.35 + 0.75 * sparsity) * waveBoost;
    col += whiteCore * exp(-minRing / max(uGlow * 0.45, 0.002)) * (0.5 + 0.8 * diagWave);
    col *= smoothstep(1.02, 0.35, length(uv));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
