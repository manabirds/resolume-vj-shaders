/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "VORONOI test shader - Stained glass faceted cells with neon edge glow (Layer 4)",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define TAU 6.28318530718

vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale;

    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TAU;
    float audioPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

    vec2 n = floor(p);
    vec2 f = fract(p);

    float F1 = 8.0;
    float F2 = 8.0;
    vec2 bestVec = vec2(0.0);
    vec2 bestId = vec2(0.0);

    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 cellId = n + g;
            vec2 rnd = hash22(cellId);
            vec2 offset = 0.5 + 0.38 * vec2(cos(t + rnd.x * TAU), sin(t + rnd.y * TAU));
            vec2 r = g + offset - f;
            float d = length(r);
            if (d < F1) {
                F2 = F1;
                F1 = d;
                bestVec = r;
                bestId = rnd;
            } else if (d < F2) {
                F2 = d;
            }
        }
    }

    // Smooth analytical border distance F2 - F1 (avoids 2x2 block quantization)
    float edgeDist = max(F2 - F1, 0.002);
    float edgeGlow = clamp(0.035 * uEdgeGlow / (edgeDist + 0.012), 0.0, 2.0);
    edgeGlow *= (1.0 + audioPulse * 0.9);

    // Cell interior palette: sapphire, indigo, amethyst
    vec3 sapphire = vec3(0.05, 0.22, 0.68);
    vec3 indigo   = vec3(0.16, 0.08, 0.52);
    vec3 amethyst = vec3(0.45, 0.10, 0.62);
    vec3 baseCol = mix(sapphire, indigo, bestId.x);
    baseCol = mix(baseCol, amethyst, bestId.y * 0.85);

    // Pseudo-facet shading from F1 and center vector
    vec2 dir = bestVec / max(F1, 0.001);
    float facetLight = 0.55 + 0.45 * dot(dir, normalize(vec2(cos(t), sin(t))));
    float facetShade = mix(1.0, facetLight * (1.0 - 0.35 * F1), clamp(uFacetDepth * 0.6, 0.0, 1.0));
    float cellPulse = 1.0 + audioPulse * (0.4 + 0.5 * bestId.x);

    // Stained-glass border color: cyan to magenta
    vec3 borderCol = mix(vec3(0.0, 0.92, 1.0), vec3(1.0, 0.18, 0.78), 0.5 + 0.5 * sin(bestId.x * TAU + t));

    vec3 col = baseCol * facetShade * cellPulse + borderCol * edgeGlow;
    col = clamp(col, 0.0, 1.0);
    gl_FragColor = vec4(col, 1.0);
}
