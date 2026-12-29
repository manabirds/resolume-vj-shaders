/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kinetic 3D Miura-ori tessellated origami architectural wall with analytical facet normals, dual-layer Z-parallax optical interference, 3-wavelength chromatic dispersion, and neon crease edges",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uFoldDepth", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uCreaseGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

mat2 rot2D(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

vec4 evalMiuraCell(vec2 p, float foldAmp, float waveTime) {
    float rowIdx = floor(p.y);
    float rowParity = mod(rowIdx, 2.0) * 2.0 - 1.0;
    float fy = fract(p.y) - 0.5;
    float zigzag = 0.28 * (0.5 + 0.5 * foldAmp) * rowParity * (0.5 - abs(fy));
    float px = p.x + zigzag;
    float colIdx = floor(px);
    float colParity = mod(colIdx, 2.0) * 2.0 - 1.0;
    float fx = fract(px) - 0.5;

    float localWave = 0.55 + 0.45 * sin(colIdx * 0.45 - rowIdx * 0.35 + waveTime);
    float tilt = foldAmp * localWave;
    float nx = colParity * tilt * 0.85;
    float ny = rowParity * tilt * 0.52 * (1.0 - 0.25 * colParity);
    float nz = 1.0;

    float edgeX = abs(fx);
    float edgeY = abs(fy);
    float creaseDist = min(0.5 - edgeX, 0.5 - edgeY);
    float ridgeType = step(0.5 - edgeX, 0.5 - edgeY);
    return vec4(normalize(vec3(nx, ny, nz)), creaseDist * 100.0 + ridgeType);
}

vec3 shadeMiuraLayer(
    vec2 p,
    float foldAmp,
    float waveTime,
    vec3 keyLight,
    vec3 rimLight,
    float creaseEnergy,
    float dispOffset
) {
    vec4 cellC = evalMiuraCell(p, foldAmp, waveTime);
    vec3 nrm = cellC.xyz;
    float packed = cellC.w;
    float ridgeType = fract(packed);
    float creaseDist = floor(packed) * 0.01;

    float aa = max(fwidth(creaseDist), 0.0025);
    float lineCore = 1.0 - smoothstep(0.008, 0.008 + aa * 1.4, creaseDist);
    float lineHalo = exp(-creaseDist * 14.0);

    vec4 cellR = evalMiuraCell(p + vec2(dispOffset, 0.0), foldAmp, waveTime);
    vec4 cellB = evalMiuraCell(p - vec2(dispOffset, 0.0), foldAmp, waveTime);
    float distR = floor(cellR.w) * 0.01;
    float distB = floor(cellB.w) * 0.01;
    float dispR = 1.0 - smoothstep(0.008, 0.008 + aa * 1.6, distR);
    float dispB = 1.0 - smoothstep(0.008, 0.008 + aa * 1.6, distB);

    vec3 viewDir = normalize(vec3(0.0, 0.0, 1.0));
    float diffKey = max(dot(nrm, keyLight), 0.0);
    float diffRim = max(dot(nrm, rimLight), 0.0);
    vec3 halfVec = normalize(keyLight + viewDir);
    float spec = pow(max(dot(nrm, halfVec), 0.0), 28.0);
    float fresnel = pow(clamp(1.0 - max(dot(nrm, viewDir), 0.0), 0.0, 1.0), 3.0);

    float brush = 0.92 + 0.08 * sin(p.x * 42.0 + nrm.x * 6.0);
    vec3 facetBase = mix(vec3(0.035, 0.048, 0.075), vec3(0.085, 0.115, 0.165), diffKey);
    facetBase *= brush;
    facetBase += vec3(0.14, 0.24, 0.36) * diffRim * 0.45;
    facetBase += vec3(0.55, 0.72, 0.95) * spec * 0.65;
    facetBase += vec3(0.18, 0.48, 0.68) * fresnel * 0.35;

    vec3 mountainCol = vec3(0.15, 0.85, 1.0);
    vec3 valleyCol = vec3(0.88, 0.28, 0.95);
    vec3 creaseHue = mix(mountainCol, valleyCol, ridgeType);
    vec3 dispersedCrease = vec3(
        mix(lineCore, dispR, 0.55),
        lineCore,
        mix(lineCore, dispB, 0.55)
    );

    vec3 neon = dispersedCrease * creaseHue * (1.25 + creaseEnergy * 1.4);
    neon += creaseHue * lineHalo * (0.28 + creaseEnergy * 0.35) * uCreaseGlow;
    return facetBase + neon * uCreaseGlow;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loopAngle = (TIME / 8.0) * TAU;
    float waveTime = TIME * uSpeed * 1.5 + sin(loopAngle) * 0.35;
    float foldAmp = uFoldDepth * (0.72 + 0.28 * sin(loopAngle + waveTime * 0.4) + 0.65 * bass);

    float lightAngle = loopAngle + med * 1.4;
    vec3 keyLight = normalize(vec3(cos(lightAngle) * 0.75, sin(lightAngle) * 0.6, 0.82));
    vec3 rimLight = normalize(vec3(-cos(lightAngle + 0.9), -sin(lightAngle) * 0.5, 0.45));

    vec2 camSway = vec2(sin(loopAngle), cos(loopAngle * 2.0)) * 0.04;
    vec2 pFront = (uv + camSway * 0.5) * rot2D(0.08 * sin(loopAngle * 0.5)) * uCellScale;
    vec2 pBack = (uv * 1.38 - camSway * 1.15) * rot2D(-0.14 + 0.06 * cos(loopAngle)) * uCellScale + vec2(1.7, -0.9);

    vec3 frontCol = shadeMiuraLayer(pFront, foldAmp, waveTime, keyLight, rimLight, high, 0.012 + 0.01 * high);
    vec3 backCol = shadeMiuraLayer(pBack, foldAmp * 0.8, -waveTime * 0.75, keyLight, rimLight, high * 0.6, 0.022);

    float zFog = exp(-1.15);
    vec3 fogTint = vec3(0.02, 0.035, 0.065);
    float interMask = smoothstep(0.2, 0.95, 0.5 + 0.5 * sin(pFront.x * 1.2 - pBack.y * 0.9 + loopAngle));

    vec3 col = mix(frontCol, frontCol + backCol * zFog * (0.45 + 0.35 * interMask), 0.85);
    col = mix(col, fogTint, 0.12 * (1.0 - exp(-length(uv) * 0.7)));

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
