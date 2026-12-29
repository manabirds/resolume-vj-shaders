/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami wall with analytical facet normals, metallic specular lighting, neon creases, and DMX rail bloom",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash12(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
    float mid = pow(clamp(audioMed * uAudioGain, 0.0, 1.0), 2.5);
    float high = pow(clamp(audioHigh * uAudioGain, 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float drive = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));

    vec2 grid = uv * uCellScale;
    float colIdx = floor(grid.x);
    float colParity = mod(colIdx, 2.0) * 2.0 - 1.0;

    float foldWave = 0.65 + 0.35 * sin(grid.x * 0.7 - grid.y * 0.45 - drive * 2.0);
    float amp = uFoldDepth * (0.7 + 0.55 * bass) * foldWave;

    float shear = 0.38 * colParity;
    vec2 cell = vec2(fract(grid.x) - 0.5, fract(grid.y + grid.x * shear) - 0.5);
    float rowIdx = floor(grid.y + grid.x * shear);
    float rowParity = mod(rowIdx, 2.0) * 2.0 - 1.0;

    float sx = sign(cell.x + 1e-5);
    float sy = sign(cell.y + 1e-5);
    vec3 facetN = normalize(vec3(-colParity * amp * 1.15, -sy * rowParity * amp * 0.85, 1.0));

    float lightAngle = tau + mid * 1.25;
    vec3 keyLight = normalize(vec3(cos(lightAngle) * 0.75, sin(lightAngle) * 0.65, 0.85));
    vec3 rimLight = normalize(vec3(-0.7, 0.5, 0.35));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);

    float diff = max(dot(facetN, keyLight), 0.0);
    vec3 halfVec = normalize(keyLight + viewDir);
    float spec = pow(max(dot(facetN, halfVec), 0.0), 38.0);
    float rim = pow(clamp(1.0 - max(dot(facetN, viewDir), 0.0), 0.0, 1.0), 2.5) * max(dot(facetN, rimLight), 0.0);

    vec3 baseMetal = mix(vec3(0.018, 0.024, 0.042), vec3(0.045, 0.065, 0.11), diff);
    vec3 facetCol = baseMetal + vec3(0.28, 0.55, 0.85) * spec * 0.65 + vec3(0.15, 0.42, 0.75) * rim * 0.8;

    float dX = abs(cell.x);
    float dY = abs(cell.y);
    float edgeX = 0.5 - dX;
    float edgeY = 0.5 - dY;
    float dCrease = min(min(edgeX, edgeY), dY);

    float fw = max(fwidth(dCrease), 0.002);
    float lineSharp = smoothstep(fw * 2.2, 0.0, dCrease);

    float segHash = hash12(vec2(colIdx, floor(grid.y * 2.0)));
    float dmxPulse = pow(max(0.0, sin(segHash * 6.2831853 + (colIdx + rowIdx) * 0.4 - drive * 2.0)), 5.0);
    float creaseBloom = exp(-dCrease * 24.0) * (0.25 + 0.85 * dmxPulse);

    vec3 mountainCol = vec3(0.15, 0.88, 1.0);
    vec3 valleyCol = vec3(0.95, 0.28, 0.82);
    vec3 creaseHue = mix(mountainCol, valleyCol, step(0.0, colParity * rowParity));
    vec3 creaseLight = creaseHue * (lineSharp * 0.9 + creaseBloom * 0.75) * (0.55 + uCreaseGlow * 0.85) * (1.0 + high * 0.9);

    vec2 frameAbs = abs(uv);
    float railDist = min(abs(frameAbs.x - 0.46), abs(frameAbs.y - 0.42));
    float railCoord = frameAbs.x > frameAbs.y ? uv.y : uv.x;
    float railCell = floor(railCoord * 28.0);
    float railFract = fract(railCoord * 28.0) - 0.5;
    float railHash = hash12(vec2(railCell, 19.0));
    float railChase = pow(max(0.0, sin(railHash * 6.2831853 - drive * 2.0)), 6.0);
    float railSeg = smoothstep(0.45, 0.25, abs(railFract));

    float railCore = exp(-railDist * 130.0) * (0.4 + 1.1 * railChase);
    float railHalo = exp(-railDist * 20.0) * (0.1 + 0.55 * railChase) * uCreaseGlow;
    vec3 railCol = mix(vec3(0.15, 0.72, 1.0), vec3(1.0, 0.92, 0.98), railChase) * (railCore + railHalo) * railSeg;

    vec3 col = facetCol + creaseLight + railCol;
    col = (1.0 - exp(-col * 1.3));

    gl_FragColor = vec4(col, 1.0);
}
