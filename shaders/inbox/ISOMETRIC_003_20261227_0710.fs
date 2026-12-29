/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Isometric wireframe cube lattice with cell-hash sparsity, diagonal luminous phase wave, and segmented DMX-style rail pixel chase",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uWaveWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uFillDropout", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.85 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 0.78, "MIN": -3.14159, "MAX": 3.14159 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

float cellHash(vec2 id) {
    return fract(sin(dot(id, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loopAngle = (TIME / 8.0) * TAU;
    vec2 p = uv * uScale * uCellDensity;

    // 3-axis isometric hexagonal projection (120-degree basis)
    vec2 ax1 = vec2(1.0, 0.0);
    vec2 ax2 = vec2(-0.5, 0.8660254);
    vec2 ax3 = vec2(-0.5, -0.8660254);

    vec3 iso = vec3(dot(p, ax1), dot(p, ax2), dot(p, ax3));
    vec3 cellId3 = floor(iso);
    vec3 f = fract(iso) - 0.5;

    // Quantize hex-rhombic cube cell ID
    vec2 cubeId = vec2(cellId3.x - cellId3.y, cellId3.y - cellId3.z);
    float rnd = cellHash(cubeId);
    float activeCell = step(uFillDropout, rnd);

    // Wireframe edges across the 3 isometric axes
    vec3 edgeDist3 = 0.5 - abs(f);
    float edgeDist = min(edgeDist3.x, min(edgeDist3.y, edgeDist3.z));
    float aa = max(fwidth(edgeDist), 0.0025);
    float wireCore = (1.0 - smoothstep(0.018, 0.018 + aa * 1.6, edgeDist)) * activeCell;
    float wireHalo = exp(-edgeDist * 18.0) * activeCell;

    // Segmented DMX-style perimeter/rail pixel chase along cube rails
    float railCoord = fract((dot(p, ax1) + dot(p, ax2)) * 2.0);
    float dmxSeg = floor(railCoord * 8.0) / 8.0;
    float chasePhase = fract(dmxSeg - TIME * uSpeed * (0.45 + 0.55 * rnd) + rnd * 4.0);
    float dmxPulse = exp(-chasePhase * 4.5) * step(0.15, abs(sin(dmxSeg * PI * 8.0)));
    float dmxGlow = wireCore * (0.35 + 1.35 * dmxPulse * (0.5 + highBand));

    // Diagonal sweeping brightness wave
    vec2 waveDir = vec2(cos(uDirection), sin(uDirection));
    float wavePos = dot(uv, waveDir) - mod(TIME * uSpeed * 0.45, 2.6) + 1.3;
    float diagWave = exp(-pow(wavePos / max(uWaveWidth, 0.08), 2.0));
    float waveEnergy = diagWave * (0.65 + 1.65 * lowBand) + 0.25 * (0.5 + 0.5 * sin(loopAngle + rnd * TAU));

    // Multi-layer core + halo bloom
    vec3 colIce = vec3(0.92, 0.98, 1.0);
    vec3 colCyan = vec3(0.08, 0.82, 1.0);
    vec3 colIndigo = vec3(0.18, 0.24, 0.92);

    vec3 railHue = mix(colIndigo, colCyan, clamp(diagWave + midBand * 0.6, 0.0, 1.0));
    railHue = mix(railHue, colIce, clamp(dmxPulse * diagWave, 0.0, 1.0));

    vec3 col = railHue * (dmxGlow * (0.85 + waveEnergy) + wireHalo * 0.45 * uGlow * (0.4 + waveEnergy));
    col += colIce * wireCore * diagWave * (0.6 + 1.1 * lowBand);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
