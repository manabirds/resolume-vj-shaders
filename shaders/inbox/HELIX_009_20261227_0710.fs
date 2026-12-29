/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Pseudo-3D double-helix strands and bridge rungs with segmented DMX rail pixel chase and multi-layer core halo bloom","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.9,"MIN":0.0,"MAX":3.5},{"NAME":"uTwist","TYPE":"float","DEFAULT":3.2,"MIN":1.0,"MAX":8.0},{"NAME":"uRungFreq","TYPE":"float","DEFAULT":12.0,"MIN":4.0,"MAX":28.0},{"NAME":"uGlow","TYPE":"float","DEFAULT":0.014,"MIN":0.004,"MAX":0.04},{"NAME":"uAudioMid","TYPE":"float","DEFAULT":0.0,"MIN":0.0,"MAX":1.0},{"NAME":"uAlphaMode","TYPE":"bool","DEFAULT":true}]}*/
float helixSegDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

float helixDmxHash(vec2 id) {
    vec3 p3 = fract(vec3(id.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float midPulse = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float animT = TIME * uSpeed;

    float diagAng = 0.52359877559;
    float ca = cos(diagAng);
    float sa = sin(diagAng);
    vec2 p = vec2(ca * uv.x - sa * uv.y, sa * uv.x + ca * uv.y);

    float phaseX = p.x * uTwist + animT;
    float y1 = sin(phaseX) * 0.24;
    float y2 = -y1;
    float z1 = cos(phaseX);
    float z2 = -z1;

    float thick1 = uGlow * (1.0 + 0.45 * z1);
    float thick2 = uGlow * (1.0 + 0.45 * z2);
    float d1 = abs(p.y - y1);
    float d2 = abs(p.y - y2);

    float fw = max(fwidth(p.y), 0.0012);
    float strandCell = floor(p.x * uRungFreq);
    float railHash = helixDmxHash(vec2(strandCell, 1.0));
    float dmxRail = smoothstep(0.45, 0.92, fract(strandCell * 0.083333 - animT * 0.65 + railHash * 0.25));

    float core1 = 1.0 - smoothstep(thick1 * 0.3, thick1 + fw * 1.4, d1);
    float halo1 = exp(-d1 / max(thick1 * 2.4, 0.008));
    float core2 = 1.0 - smoothstep(thick2 * 0.3, thick2 + fw * 1.4, d2);
    float halo2 = exp(-d2 / max(thick2 * 2.4, 0.008));

    float minRung = 1e4;
    float rungHash = 0.0;
    for (int k = -1; k <= 1; k++) {
        float cellX = floor(p.x * uRungFreq) + float(k) + 0.5;
        float rx = cellX / uRungFreq;
        float ry = sin(rx * uTwist + animT) * 0.24;
        float rd = helixSegDist(p, vec2(rx, ry), vec2(rx, -ry));
        if (rd < minRung) {
            minRung = rd;
            rungHash = helixDmxHash(vec2(cellX, 3.0));
        }
    }

    float rungCore = 1.0 - smoothstep(uGlow * 0.25, uGlow * 0.8 + fw * 1.2, minRung);
    float rungHalo = exp(-minRung / max(uGlow * 1.8, 0.006));
    float rungChase = smoothstep(0.3, 0.95, fract(rungHash - animT * 0.8));

    vec3 cyanTone = vec3(0.06, 0.88, 1.0);
    vec3 emeraldTone = vec3(0.12, 0.96, 0.66);
    vec3 iceTone = vec3(0.55, 0.85, 1.0);
    vec3 whiteTone = vec3(0.95, 0.99, 1.0);

    float depth1 = 0.55 + 0.45 * z1;
    float depth2 = 0.55 + 0.45 * z2;
    vec3 col = vec3(0.0);
    col += (whiteTone * core1 * 0.85 + cyanTone * halo1 * 0.55) * depth1 * (0.45 + 0.75 * dmxRail);
    col += (whiteTone * core2 * 0.85 + emeraldTone * halo2 * 0.55) * depth2 * (0.45 + 0.75 * dmxRail);
    col += mix(iceTone, emeraldTone, rungHash) * (rungCore * 0.8 + rungHalo * 0.42) * (0.35 + 0.65 * rungChase + 1.8 * midPulse);

    col *= smoothstep(1.15, 0.75, abs(uv.x));
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
