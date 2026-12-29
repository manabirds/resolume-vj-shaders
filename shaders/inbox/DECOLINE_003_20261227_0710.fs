/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Art Deco architectural line art with mirrored stepped arches, vertical chevron pillars, corner sunburst rays, hexagonal/triangular lattice folding with diagonal phase wave, and center logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float decoCellHash(vec2 c) {
    return fract(sin(dot(c, vec2(127.1, 311.7))) * 43758.5453123);
}

float decoLine(float val, float widthMult) {
    float g = max(fwidth(val), 1e-4);
    float d = abs(val) / g;
    return smoothstep(1.85 * widthMult, 0.35, d) + 0.32 * exp(-d * 0.55);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y) / max(uScale, 0.2);

    float lowBeat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midDrive = clamp(max(uAudioMid, audioMed), 0.0, 1.0);
    float highSpark = clamp(max(uAudioHigh, audioHigh), 0.0, 1.0);

    float loopT = TIME * 0.78539816 * uSpeed;
    float steps = floor(uStepCount + 0.5);

    // Double-line stepped Art Deco arch flanking the center safe zone
    float wingT = clamp((p.x - uCenterGap) / 0.52, 0.0, 1.0);
    float archQuant = floor(wingT * steps) / steps;
    float archY = 0.44 - archQuant * 0.34;
    float archOuter = decoLine(abs(p.y) - archY, 1.1) * step(uCenterGap - 0.02, p.x);
    float archInner = decoLine(abs(p.y) - (archY - 0.032), 0.9) * step(uCenterGap + 0.02, p.x);

    // Vertical chevron pillars outside the safe zone
    float pillarGrid = (p.x - uCenterGap) * 9.0;
    float pillarStroke = decoLine(fract(pillarGrid) - 0.5, 0.95) * step(uCenterGap, p.x) * smoothstep(0.50, 0.44, abs(p.y));
    float chevron = decoLine(fract(p.y * 8.0 + abs(p.x - uCenterGap) * 4.0 - loopT * 0.6366198) - 0.5, 0.85)
                  * smoothstep(uCenterGap + 0.04, uCenterGap + 0.14, p.x)
                  * smoothstep(0.42, 0.32, abs(p.y));

    // Corner sunburst fan rays
    vec2 cornerVec = p - vec2(uCenterGap + 0.48, 0.46);
    float rayAng = atan(cornerVec.y, cornerVec.x);
    float rays = floor(uRayCount + 0.5);
    float rayWave = sin(rayAng * rays + midDrive * 0.8);
    float sunburst = decoLine(rayWave, 0.8) * exp(-length(cornerVec) * 2.2) * step(uCenterGap + 0.06, p.x);

    // Hexagonal / triangular lattice folding with cell-hash sparsity & diagonal phase wave
    vec2 lat = p * 7.5;
    float triA = dot(lat, vec2(1.0, 0.0));
    float triB = dot(lat, vec2(-0.5, 0.8660254));
    float triC = dot(lat, vec2(-0.5, -0.8660254));
    vec2 triCell = vec2(floor(triA), floor(triB));
    float cellSparse = step(0.42, decoCellHash(triCell));

    float triEdge = min(abs(fract(triA) - 0.5), min(abs(fract(triB) - 0.5), abs(fract(triC) - 0.5)));
    float triLines = decoLine(triEdge - 0.48, 0.85) * cellSparse * smoothstep(uCenterGap + 0.05, uCenterGap + 0.25, p.x);

    float diagWave = pow(0.5 + 0.5 * sin((p.x + p.y) * 5.5 - loopT * 2.0), 3.0);
    float pillarSweep = pow(0.5 + 0.5 * sin(abs(p.y) * 9.0 - loopT * 3.0), 3.0) * (0.4 + 1.4 * lowBeat);

    // Clean center logo safe zone mask
    float safeBox = max(abs(uv.x) / uCenterGap, abs(uv.y) / (uCenterGap * 0.82));
    float safeMask = smoothstep(0.94, 1.06, safeBox);

    vec3 colPlatinum = vec3(0.90, 0.94, 0.98);
    vec3 colCyan = vec3(0.08, 0.88, 1.00);
    vec3 colChampagne = vec3(0.95, 0.84, 0.60);

    vec3 archCol = mix(colPlatinum, colCyan, 0.45 * diagWave) * (archOuter + archInner * 0.75);
    vec3 pillarCol = mix(colCyan, colPlatinum, pillarSweep) * (pillarStroke * (0.55 + 0.85 * pillarSweep) + chevron * 0.55);
    vec3 fanCol = mix(colChampagne, colPlatinum, highSpark) * sunburst * (0.5 + 0.75 * highSpark);
    vec3 latticeCol = mix(colCyan, colChampagne, 0.35) * triLines * (0.28 + 0.95 * diagWave) * (0.6 + 0.8 * lowBeat);

    vec3 col = (archCol + pillarCol + fanCol + latticeCol) * safeMask * (0.68 + uGlow * 0.92);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
