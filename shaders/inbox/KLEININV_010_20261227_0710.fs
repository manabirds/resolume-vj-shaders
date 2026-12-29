/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Kleinian Schottky circle-inversion limit set framing a center logo safe zone with segmented DMX hyperbolic rail chase and core halo bloom","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.45,"MIN":0.0,"MAX":2.0},{"NAME":"uScale","TYPE":"float","DEFAULT":1.1,"MIN":0.5,"MAX":2.2},{"NAME":"uCenterGap","TYPE":"float","DEFAULT":0.42,"MIN":0.35,"MAX":0.72},{"NAME":"uLineWidth","TYPE":"float","DEFAULT":0.02,"MIN":0.005,"MAX":0.06},{"NAME":"uGlow","TYPE":"float","DEFAULT":0.9,"MIN":0.0,"MAX":1.5},{"NAME":"uAudioGain","TYPE":"float","DEFAULT":0.75,"MIN":0.0,"MAX":2.0}]}*/
float kleinDmxHash(vec2 id) {
    vec3 p3 = fract(vec3(id.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

mat2 kleinTwistRot(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tau8 = TIME * 0.78539816339;
    float animT = TIME * uSpeed;
    float rad = length(uv);
    float safeZone = smoothstep(uCenterGap - 0.03, uCenterGap + 0.09, rad);

    vec2 q = kleinTwistRot(sin(tau8) * 0.25 + med * 0.9) * (uv * uScale);
    float breathRad = 0.92 + 0.08 * sin(tau8) + 0.16 * bass;
    float dr = 1.0;

    const int MAX_INV = 18;
    float minArc = 1e4;
    float railGlow = 0.0;
    float pearlSpark = 0.0;
    float foldDepth = 0.0;

    for (int i = 0; i < MAX_INV; i++) {
        float fi = float(i);
        q = abs(q);
        if (q.x < q.y) {
            q = q.yx;
        }
        vec2 cCenter = vec2(1.02 + 0.06 * cos(tau8 + fi * 0.2), 0.72 * breathRad);
        vec2 d = q - cCenter;
        float d2 = max(dot(d, d), 1e-5);
        float r2 = 0.62 * breathRad;

        if (d2 < r2) {
            float invScale = r2 / d2;
            q = cCenter + d * invScale;
            dr *= invScale;
            foldDepth += 1.0;
        }

        float invQ = 1.0 / max(dot(q, q), 1e-5);
        if (invQ > 1.0 && i < 12) {
            q = vec2(q.x - 0.5 * sign(q.x), q.y);
        }

        float arcDist = abs(length(q - vec2(0.55, 0.0)) - 0.48) / max(dr, 1.0);
        float fw = max(fwidth(arcDist), 0.0008);
        float core = exp(-arcDist / max(uLineWidth * 0.35, 0.002));
        float halo = exp(-arcDist / max(uLineWidth * 2.2, 0.01));
        float aaEdge = 1.0 - smoothstep(uLineWidth * 0.4, uLineWidth + fw * 1.5, arcDist);

        float arcAngle = atan(q.y, q.x);
        float segId = floor(arcAngle * 5.092958 + 16.0);
        float h = kleinDmxHash(vec2(segId, fi));
        float chase = smoothstep(0.55, 0.95, fract(segId * 0.0625 - animT * 1.25 + h * 0.3));

        minArc = min(minArc, arcDist);
        float w = exp(-fi * 0.12);
        railGlow += (aaEdge * 0.5 + core * 0.8 + halo * 0.25) * (0.45 + 0.85 * chase) * w;
        pearlSpark += pow(clamp(1.0 - arcDist * 28.0, 0.0, 1.0), 3.0) * h * high * w;
    }

    vec3 sapphire = vec3(0.10, 0.62, 1.0);
    vec3 violet = vec3(0.62, 0.28, 1.0);
    vec3 pearl = vec3(0.94, 0.98, 1.0);

    vec3 col = mix(sapphire, violet, clamp(foldDepth / 12.0, 0.0, 1.0)) * railGlow * uGlow * (0.75 + 0.9 * bass);
    col += pearl * (exp(-minArc * 95.0) * 0.85 + pearlSpark * 1.2);
    col *= safeZone * smoothstep(1.08, 0.48, rad);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
