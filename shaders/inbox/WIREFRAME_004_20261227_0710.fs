/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Perspective wireframe mountain landscape with hyperbolic circle-inversion geodesic sky arcs, horizon bloom, and audio-reactive pulse waves.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
        { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
        { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
        { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
        { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
    ]
}*/
const int FOLD_ITERS = 6;

float terrainHeight(vec2 p, float valleyMask) {
    float w1 = sin(p.x * 1.45 + sin(p.y * 0.65) * 0.8);
    float w2 = cos(p.x * 2.8 - p.y * 1.1) * 0.5;
    float w3 = sin(p.x * 5.2 + p.y * 2.3) * 0.25;
    return (0.5 + 0.5 * (w1 + w2 + w3) * 0.57) * valleyMask * uMountainHeight;
}

float geodesicArcField(vec2 pos, float loopPhase) {
    vec2 q = pos;
    float minArc = 1e4;
    for (int i = 0; i < FOLD_ITERS; i++) {
        q.x = abs(q.x) - 0.52;
        q = vec2(q.x * cos(0.35) - q.y * sin(0.35), q.x * sin(0.35) + q.y * cos(0.35));
        float rr = max(dot(q, q), 1e-5);
        if (rr < 0.72) {
            q /= rr;
        }
        float arc = abs(length(q - vec2(0.0, 0.78)) - 0.55);
        minArc = min(minArc, arc);
    }
    return minArc + 0.02 * sin(loopPhase * 2.0 + pos.x * 6.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopPhase = TIME * 0.78539816;
    float bass = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));

    float horizonY = 0.08;
    float valleyMask = smoothstep(0.16, 0.92, abs(uv.x));
    float belowMask = step(uv.y, horizonY);

    vec2 p = vec2(uv.x, 1.0) / max(horizonY - uv.y, 0.001);
    p.y -= TIME * uSpeed;

    float elev = terrainHeight(p, valleyMask);
    vec2 pElev = vec2(uv.x, 1.0) / max(horizonY - (uv.y - elev * 0.14 / max(p.y * 0.15 + 1.0, 1.0)), 0.001);
    pElev.y -= TIME * uSpeed;

    vec2 gridCoord = pElev * uGridDensity;
    vec2 cell = abs(fract(gridCoord - 0.5) - 0.5);
    vec2 fw = max(fwidth(gridCoord), vec2(1e-4));
    vec2 lineDist = cell / fw;
    float gridLine = 1.0 - min(min(lineDist.x, lineDist.y), 1.0);
    float gridGlow = exp(-min(cell.x, cell.y) * 14.0) * 0.45;

    float pulseWave = exp(-abs(fract(pElev.y * 0.12 - loopPhase * 0.3183) - 0.5) * 18.0) * (0.25 + bass * 2.2);
    float distFade = exp(-max(horizonY - uv.y, 0.0) * 0.15) * smoothstep(horizonY, horizonY - 0.04, uv.y);

    vec2 skyPos = vec2(uv.x, max(uv.y - horizonY, 0.0));
    float geoDist = geodesicArcField(skyPos * 1.15, loopPhase);
    float geoFw = max(fwidth(geoDist), 1e-4);
    float geoArc = (1.0 - smoothstep(0.004, 0.014 + geoFw, geoDist)) * step(horizonY - 0.01, uv.y);
    float perimShimmer = exp(-geoDist * 32.0) * (0.4 + 0.6 * sin(loopPhase * 4.0 + abs(uv.x) * 12.0));

    float horizonBloom = exp(-abs(uv.y - horizonY) * (14.0 - min(uHorizonGlow * 3.0, 8.0))) * uHorizonGlow;

    vec3 cyan = vec3(0.08, 0.85, 1.0);
    vec3 iceBlue = vec3(0.38, 0.68, 1.0);
    vec3 whiteCore = vec3(0.95, 0.99, 1.0);

    vec3 terrainCol = mix(iceBlue, cyan, valleyMask) * (gridLine + gridGlow) * belowMask * distFade;
    terrainCol += whiteCore * gridLine * pulseWave * belowMask;
    terrainCol += mix(cyan, whiteCore, 0.55) * (geoArc + perimShimmer * 0.35 * step(horizonY, uv.y));
    terrainCol += mix(iceBlue, whiteCore, 0.4) * horizonBloom * (0.65 + bass * 0.9);

    vec3 col = terrainCol * smoothstep(1.25, 0.55, length(uv * vec2(0.85, 1.0)));
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
