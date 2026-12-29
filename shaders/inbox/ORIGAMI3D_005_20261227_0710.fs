/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori origami wall with hexagonal triangular folding, cell-hash sparsity, diagonal phase wave, analytical facet normals, and neon creases",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash21(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * 0.1031);
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

vec3 origamiPalette(float t, float sparse) {
    vec3 darkSlate = vec3(0.04, 0.06, 0.10);
    vec3 brushedTeal = vec3(0.09, 0.22, 0.30);
    vec3 copperAccent = vec3(0.55, 0.22, 0.10);
    vec3 baseCol = mix(darkSlate, brushedTeal, clamp(t, 0.0, 1.0));
    return mix(baseCol, copperAccent, sparse * 0.65);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float activeGate = smoothstep(0.0, 0.05, uSpeed);
    float phaseShift = cyc * activeGate + 0.75 * sin(cyc) * uSpeed;

    float diagCoord = uv.x * 0.78 + uv.y * 0.62;
    float diagWave = exp(-pow(sin(diagCoord * 3.14159265 - phaseShift), 2.0) * 5.5);

    vec2 p = uv * uCellScale;
    float row = floor(p.y);
    float rowParity = mod(row, 2.0) * 2.0 - 1.0;

    float foldTravel = 0.5 + 0.5 * sin(p.x * 0.42 + p.y * 0.28 - phaseShift);
    float skew = 0.32 * (fract(p.y) - 0.5) * rowParity;
    vec2 q = vec2(p.x + skew, p.y);

    vec2 cellId = floor(q);
    vec2 f = fract(q) - 0.5;

    float triSide = step(f.y, f.x) * 2.0 - 1.0;
    vec2 hexBasis = vec2(abs(f.x) * 0.8660254 + f.y * 0.5, abs(f.y));
    float hexFoldDist = abs(hexBasis.x - 0.38);

    float cellRnd = hash21(cellId + vec2(triSide * 7.0, row * 3.0));
    float sparseFacet = smoothstep(0.62, 0.94, cellRnd);

    float amp = uFoldDepth * (0.65 + 0.55 * foldTravel + 0.65 * bass + 0.25 * diagWave);
    float nx = amp * rowParity * (0.85 * triSide + 0.35 * sign(f.x));
    float ny = amp * (0.72 * sign(f.y) - 0.28 * triSide);
    vec3 normal = normalize(vec3(nx, ny, 1.0));

    float lightAngle = phaseShift + med * 1.6;
    vec3 keyLight = normalize(vec3(cos(lightAngle) * 0.85, sin(lightAngle) * 0.72, 0.90));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(keyLight + viewDir);

    float diff = max(dot(normal, keyLight), 0.0);
    float spec = pow(max(dot(normal, halfVec), 0.0), 36.0);
    float rim = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);

    vec3 facetAlbedo = origamiPalette(0.5 + 0.5 * triSide * rowParity, sparseFacet);
    vec3 lit = facetAlbedo * (0.28 + 1.15 * diff) + vec3(0.65, 0.85, 1.0) * spec * (0.65 + med * 0.9);
    lit += vec3(0.18, 0.42, 0.75) * rim * (0.55 + 0.45 * diagWave);

    float dX = abs(abs(f.x) - 0.5);
    float dY = abs(abs(f.y) - 0.5);
    float dDiag = abs(f.x - f.y) * 0.70710678;
    float edgeDist = min(min(dX, dY), min(dDiag, hexFoldDist * 1.4));

    float fw = max(fwidth(edgeDist), 0.002);
    float creaseLine = 1.0 - smoothstep(0.0, fw * 1.6 + 0.015, edgeDist);
    float creaseHalo = exp(-edgeDist * 16.0);

    vec3 mountainCol = vec3(0.15, 0.92, 1.0);
    vec3 valleyCol   = vec3(0.95, 0.25, 0.78);
    vec3 creaseCol = mix(valleyCol, mountainCol, 0.5 + 0.5 * rowParity * triSide);
    creaseCol = mix(creaseCol, vec3(1.0, 0.92, 0.75), diagWave * 0.75);

    float creaseEnergy = uCreaseGlow * (0.6 + 1.2 * high + 0.9 * diagWave);
    vec3 col = lit + creaseCol * (creaseLine * 1.35 + creaseHalo * 0.35) * creaseEnergy;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
