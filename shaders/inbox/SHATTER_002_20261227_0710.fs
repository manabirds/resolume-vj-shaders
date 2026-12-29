/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hyperbolic Circle-Inversion Radial Voronoi Impact-Glass Fracture Veins with Transparent Shards [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0, "LABEL": "Shock Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0, "LABEL": "Fracture Scale" },
    { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09, "LABEL": "Crack Width" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Vein Glow" },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0, "LABEL": "Audio Gain" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

float voronoiEdge(vec2 x, float t) {
    vec2 n = floor(x);
    vec2 f = fract(x);

    vec2 mg = vec2(0.0);
    vec2 mr = vec2(0.0);
    float md = 8.0;

    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.38 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            float d = dot(r, r);
            if (d < md) {
                md = d;
                mr = r;
                mg = g;
            }
        }
    }

    float edgeDist = 8.0;
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 g = mg + vec2(float(i), float(j));
            vec2 o = hash22(n + g);
            o = 0.5 + 0.38 * sin(t + 6.2831853 * o);
            vec2 r = g + o - f;
            if (dot(mr - r, mr - r) > 1e-5) {
                edgeDist = min(edgeDist, dot(0.5 * (mr + r), normalize(r - mr)));
            }
        }
    }
    return edgeDist;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float safeMask = smoothstep(0.35, 0.46, r);
    if (safeMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }

    float invDenom = max(dot(uv, uv), 1e-4);
    vec2 hyperUv = uv / (0.65 + 0.55 * invDenom);
    float hR = length(hyperUv);
    float hTheta = atan(hyperUv.y, hyperUv.x + 1e-6);

    vec2 radialCoord = vec2(log(max(hR, 1e-3)) * 1.35, hTheta * 1.9098593) * (uScale * 0.45);
    float animPhase = loopT * floor(uSpeed * 2.0 + 0.5) * 0.5 + 0.4 * med;

    float split = 0.015 * high;
    float eR = voronoiEdge(radialCoord + vec2(split, 0.0), animPhase);
    float eG = voronoiEdge(radialCoord, animPhase);
    float eB = voronoiEdge(radialCoord - vec2(split, 0.0), animPhase);

    float aa = max(fwidth(eG), 1e-4);
    float veinR = 1.0 - smoothstep(0.0, uCrackWidth + aa * 1.5, eR);
    float veinG = 1.0 - smoothstep(0.0, uCrackWidth + aa * 1.5, eG);
    float veinB = 1.0 - smoothstep(0.0, uCrackWidth + aa * 1.5, eB);

    float shockwave = 0.5 + 0.5 * sin(r * 16.0 - loopT * 2.0);
    float shockBoost = 0.65 + 1.35 * bass * pow(shockwave, 2.0);
    float perimShimmer = smoothstep(0.55, 0.95, r) * (0.35 + 0.95 * high);

    vec3 colCyan = vec3(0.22, 0.74, 0.97);
    vec3 colWhite = vec3(0.96, 0.99, 1.00);
    vec3 colSplit = vec3(veinR, veinG, veinB);

    vec3 col = colCyan * colSplit * uGlow * shockBoost;
    col += colWhite * pow(veinG, 2.2) * (0.8 + 0.6 * shockBoost + perimShimmer);
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
