/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "VORONOI - Layer 4 kaleidoscopic N-fold angular sector Voronoi stained glass around a dark center logo-safe zone with F2-F1 neon borders and pseudo-facet shading.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
const float PI = 3.14159265359;
const float TAU = 6.28318530718;

vec2 cellHash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

vec2 kaleidoSectorFold(vec2 p, float sectors, float rotOffset) {
    float r = length(p);
    float a = atan(p.y, p.x) + rotOffset;
    float sectorAngle = TAU / sectors;
    a = mod(a, sectorAngle);
    a = abs(a - sectorAngle * 0.5);
    return vec2(cos(a), sin(a)) * r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float mid = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float rotPhase = tau8 * 0.25 * max(0.25, uSpeed);
    vec2 folded = kaleidoSectorFold(uv, 8.0, rotPhase);

    vec2 p = folded * uScale;
    vec2 nCell = floor(p);
    vec2 fCell = fract(p);

    float f1 = 8.0;
    float f2 = 8.0;
    vec2 minVec = vec2(0.0);
    vec2 minID = vec2(0.0);

    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 id = nCell + g;
            vec2 rnd = cellHash22(id);
            vec2 jitter = 0.5 + 0.42 * vec2(
                cos(tau8 * max(0.5, floor(uSpeed + 0.5)) + rnd.x * TAU),
                sin(tau8 * max(0.5, floor(uSpeed + 0.5)) + rnd.y * TAU)
            );
            vec2 rVec = g + jitter - fCell;
            float d = dot(rVec, rVec);
            if (d < f1) {
                f2 = f1;
                f1 = d;
                minVec = rVec;
                minID = id;
            } else if (d < f2) {
                f2 = d;
            }
        }
    }

    float dist1 = sqrt(f1);
    float dist2 = sqrt(f2);
    float borderDist = max(dist2 - dist1, 0.0005);

    vec2 idHash = cellHash22(minID);
    vec3 sapphire = vec3(0.06, 0.2, 0.65);
    vec3 indigo = vec3(0.18, 0.14, 0.58);
    vec3 amethyst = vec3(0.56, 0.18, 0.78);
    vec3 cellCol = mix(sapphire, indigo, idHash.x);
    cellCol = mix(cellCol, amethyst, smoothstep(0.35, 0.95, idHash.y));

    vec3 facetDir = normalize(vec3(minVec, 0.45));
    float facetLight = 0.5 + 0.5 * dot(facetDir, normalize(vec3(0.6, 0.7, 0.5)));
    float facetShade = mix(1.0, facetLight * (1.15 - dist1 * 0.65), clamp(uFacetDepth, 0.0, 2.0));
    float cellPulse = 0.85 + 0.75 * mid * pow(0.5 + 0.5 * sin(idHash.x * TAU + tau8 * 2.0), 2.0);

    float recGlow = (0.018 * uEdgeGlow) / (borderDist + 0.014);
    vec3 borderCol = mix(vec3(0.08, 0.92, 1.0), vec3(1.0, 0.26, 0.82), 0.5 + 0.5 * sin(idHash.y * TAU + tau8));

    vec3 col = cellCol * facetShade * cellPulse + borderCol * recGlow * (1.0 + 0.85 * mid);

    float safeGap = max(uCenterGap, 0.35);
    float rUV = length(uv);
    float centerMask = smoothstep(safeGap * 0.85, safeGap + 0.14, rUV);
    float innerHalo = exp(-abs(rUV - (safeGap + 0.04)) * 28.0) * (0.25 + 0.55 * mid);
    col = col * centerMask + borderCol * innerHalo * centerMask;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
