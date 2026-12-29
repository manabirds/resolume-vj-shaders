/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mirrored architectural lattice of hollow floating isometric wireframe cubes with stepped geometric arches, cell-hash sparsity, and sweeping diagonal brightness waves. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.08, "MAX": 0.8 },
    { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 0.85 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float isoHash(vec3 id) {
    return fract(sin(dot(id, vec3(127.1, 311.7, 74.7))) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    // Bilateral mirror architectural framing
    vec2 p = vec2(abs(uv.x), uv.y) / max(uScale, 0.15);

    float lowBeat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midDrive = clamp(max(uAudioMid, audioMed), 0.0, 1.0);
    float highSpark = clamp(max(uAudioHigh, audioHigh), 0.0, 1.0);

    float loopT = TIME * 0.78539816 * uSpeed;
    float dirSign = uDirection >= 0.0 ? 1.0 : -1.0;

    // 3-axis isometric triangular/hexagonal dot-product projection
    vec2 ax1 = vec2(1.0, 0.0);
    vec2 ax2 = vec2(-0.5, 0.8660254);
    vec2 ax3 = vec2(-0.5, -0.8660254);

    vec2 q = p * uCellDensity + vec2(0.0, dirSign * loopT * 0.3183099);
    float c1 = dot(q, ax1);
    float c2 = dot(q, ax2);
    float c3 = dot(q, ax3);

    vec3 cellId = vec3(floor(c1), floor(c2), floor(c3));
    float f1 = abs(fract(c1) - 0.5);
    float f2 = abs(fract(c2) - 0.5);
    float f3 = abs(fract(c3) - 0.5);

    // Distance to nearest isometric cube wireframe edge (where fract approaches 0 or 1)
    float d1 = (0.5 - f1) / max(fwidth(c1), 1e-4);
    float d2 = (0.5 - f2) / max(fwidth(c2), 1e-4);
    float d3 = (0.5 - f3) / max(fwidth(c3), 1e-4);
    float dEdge = min(d1, min(d2, d3));

    float wire = smoothstep(2.0, 0.35, dEdge) + 0.35 * exp(-dEdge * 0.45);
    float vertexNode = exp(-max(d1 + d2, 0.0) * 0.35) + exp(-max(d2 + d3, 0.0) * 0.35) + exp(-max(d1 + d3, 0.0) * 0.35);

    // Cell-hash sparsity so Layer 4 remains visible behind the mesh
    float hCell = isoHash(cellId);
    float cellAlive = step(uFillDropout, hCell);
    float cellPulse = 0.55 + 0.45 * sin(hCell * 6.2831853 + loopT * 2.0 + midDrive * 2.0);

    // Stepped geometric arch silhouette & vertical edge-sweep pulses
    float stepX = floor(p.x * 5.0);
    float archCeiling = 0.72 - 0.09 * stepX;
    float archMask = smoothstep(archCeiling + 0.06, archCeiling - 0.06, p.y) * smoothstep(-0.78, -0.58, p.y);
    float archStepLine = abs(p.y - archCeiling);
    float archEdge = smoothstep(2.0, 0.3, archStepLine / max(fwidth(archStepLine), 1e-4));

    float vertSweepY = sin(loopT * 2.0) * 0.55;
    float vertPulse = exp(-abs(p.y - vertSweepY) * 10.0) * smoothstep(0.12, 0.45, p.x);

    // Luminous diagonal brightness wave
    float diagCoord = (p.x * 0.7 + p.y * 0.7) - dirSign * (fract(TIME * uSpeed * 0.125) * 2.8 - 1.4);
    float diagWave = exp(-(diagCoord * diagCoord) / max(uWaveWidth * uWaveWidth, 0.005));

    vec3 colIndigo = vec3(0.18, 0.22, 0.85);
    vec3 colCyan = vec3(0.06, 0.88, 1.00);
    vec3 colIce = vec3(0.92, 0.98, 1.00);

    float waveMix = clamp(diagWave * (0.65 + 0.95 * lowBeat) + vertPulse * 0.55, 0.0, 1.0);
    vec3 cubeHue = mix(colIndigo, colCyan, cellPulse);
    cubeHue = mix(cubeHue, colIce, waveMix * 0.85);

    vec3 col = cubeHue * wire * cellAlive * archMask * (0.35 + 1.1 * waveMix);
    col += colIce * vertexNode * cellAlive * archMask * (0.25 + 0.65 * highSpark);
    col += mix(colCyan, colIce, 0.6) * archEdge * (0.35 + 0.65 * lowBeat);
    col *= (0.68 + uGlow * 0.92);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
