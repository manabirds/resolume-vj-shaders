/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3D perspective-projected analytical Fibonacci phyllotaxis spiral with rotating camera, depth-attenuated luminous rails, glowing diamond vertex dwell hotspots, and dark center dot. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArmA", "TYPE": "float", "DEFAULT": 13.0, "MIN": 5.0, "MAX": 34.0 },
    { "NAME": "uArmB", "TYPE": "float", "DEFAULT": 21.0, "MIN": 8.0, "MAX": 55.0 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.15, "MAX": 0.9 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat3 phylloCam(float ax, float ay, float az) {
    float cx = cos(ax); float sx = sin(ax);
    float cy = cos(ay); float sy = sin(ay);
    float cz = cos(az); float sz = sin(az);
    mat3 rx = mat3(1.0, 0.0, 0.0, 0.0, cx, -sx, 0.0, sx, cx);
    mat3 ry = mat3(cy, 0.0, sy, 0.0, 1.0, 0.0, -sy, 0.0, cy);
    mat3 rz = mat3(cz, -sz, 0.0, sz, cz, 0.0, 0.0, 0.0, 1.0);
    return rz * ry * rx;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lowBeat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midDrive = clamp(max(uAudioMid, audioMed), 0.0, 1.0);
    float highSpark = clamp(max(uAudioHigh, audioHigh), 0.0, 1.0);

    float loopT = TIME * 0.78539816 * uSpeed;
    mat3 cam = phylloCam(0.38 + 0.14 * sin(loopT), 0.28 * cos(loopT) + 0.2 * midDrive, loopT * 0.25);

    // Intersect 3D camera ray with tilted paraboloid spiral surface
    vec3 rayO = vec3(0.0, 0.0, 2.3);
    vec3 rayD = normalize(vec3(uv, -1.75));
    vec3 planeN = cam * vec3(0.0, 0.0, 1.0);
    float denom = dot(rayD, planeN);
    float hitT = -dot(rayO, planeN) / (sign(denom) * max(abs(denom), 0.12));
    vec3 localP = transpose(cam) * (rayO + rayD * hitT);
    vec2 p = localP.xy / max(uScale, 0.2);

    float r = length(p);
    float theta = atan(p.y, p.x);
    float depthAtten = exp(-max(hitT - 1.55, 0.0) * 0.42);

    // Analytic interlocking Fibonacci logarithmic spiral waves
    float armA = floor(uArmA + 0.5);
    float armB = floor(uArmB + 0.5);
    float logR = log(max(r, 1e-3));

    float phaseA = armA * theta + armB * logR + loopT * 2.0;
    float phaseB = armB * theta - armA * logR - loopT * 1.0;

    float wA = sin(phaseA);
    float wB = sin(phaseB);

    float gradA = max(fwidth(phaseA), 1e-4);
    float gradB = max(fwidth(phaseB), 1e-4);
    float railA = smoothstep(1.9, 0.35, abs(wA) / gradA);
    float railB = smoothstep(1.9, 0.35, abs(wB) / gradB);

    // Glowing diamond nodes at spiral rail intersections (vertex dwell hotspots)
    float diamondField = max(abs(wA), abs(wB));
    float nodeThresh = uNodeSize * (0.85 + 0.45 * lowBeat);
    float gradDia = max(fwidth(diamondField), 1e-4);
    float diamondNode = smoothstep(nodeThresh + gradDia * 1.5, nodeThresh * 0.35, diamondField);
    float nodeHalo = exp(-diamondField * (4.2 - 1.8 * uNodeSize));

    float centerMask = smoothstep(uCenterGap - 0.025, uCenterGap + 0.04, r);
    float outerMask = 1.0 - smoothstep(0.68, 1.05, r);

    vec3 colIce = vec3(0.94, 0.99, 1.00);
    vec3 colCyan = vec3(0.06, 0.88, 1.00);
    vec3 colAqua = vec3(0.18, 0.98, 0.78);
    vec3 colViolet = vec3(0.45, 0.16, 0.95);

    float radialT = clamp((r - uCenterGap) / 0.65, 0.0, 1.0);
    vec3 spiralHue = mix(colIce, colCyan, smoothstep(0.0, 0.35, radialT));
    spiralHue = mix(spiralHue, colAqua, smoothstep(0.25, 0.65, radialT));
    spiralHue = mix(spiralHue, colViolet, smoothstep(0.55, 1.0, radialT));

    float beatWave = 0.55 + 0.45 * sin(logR * 6.0 - loopT * 3.0);
    vec3 railCol = spiralHue * (railA + railB) * 0.32 * (0.5 + 0.75 * highSpark);
    vec3 nodeCol = mix(spiralHue, colIce, 0.45 + 0.35 * lowBeat) * (diamondNode + nodeHalo * 0.55) * (0.75 + 0.95 * lowBeat + 0.4 * beatWave);

    vec3 col = (railCol + nodeCol) * depthAtten * centerMask * outerMask * (0.68 + uGlow * 0.95);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
