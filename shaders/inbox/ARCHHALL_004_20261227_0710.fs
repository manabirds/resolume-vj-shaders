/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Infinite neon arch corridor with analytic perspective, wet mirror floor reflections, and hyperbolic circle-inversion geodesic arcs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define TAU 6.28318530718

float sdRoundedArch(vec2 p, float w, float h) {
    // Rounded arch profile: vertical side pillars smoothly joining semicircular vault
    float archTop = length(vec2(p.x, max(p.y - h * 0.35, 0.0))) - w;
    float sideDist = abs(p.x) - w;
    float d = (p.y > h * 0.35) ? archTop : sideDist;
    return abs(d);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float low  = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(uAudioMid, audioMed),  0.0, 1.0), 2.5);
    float high = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float isFloor = step(uv.y, 0.0);

    // Wet mirror floor reflection with procedural surface ripple distortion
    vec2 viewUv = uv / max(uScale, 0.1);
    float floorDepth = 0.28 / max(-viewUv.y + 0.04, 0.02);
    float ripple = sin(viewUv.x * 26.0 + floorDepth * 3.5 - tLoop * 4.0)
                 * cos(floorDepth * 5.0 + tLoop * 2.0);
    vec2 reflUv = vec2(viewUv.x + ripple * 0.018 * uReflectBlur, -viewUv.y + ripple * 0.012 * uReflectBlur);
    vec2 pScreen = mix(viewUv, reflUv, isFloor);

    // Hyperbolic circle-inversion folding with safe dot-product guard for geodesic vault arcs
    float invDenom = max(dot(pScreen, pScreen), 0.16);
    vec2 hypP = pScreen / invDenom;
    float geodesicArc = abs(sin(hypP.x * 2.2) * cos(hypP.y * 2.2 + tLoop));
    float geoShimmer = pow(clamp(1.0 - geodesicArc, 0.0, 1.0), 6.0) * (0.25 + 0.75 * high);

    // Analytic perspective arch corridor loop (constant bounds)
    float spacing = max(uArchSpacing, 0.18);
    float travel = TIME * uSpeed * 1.35;
    float zOffset = fract(travel / spacing) * spacing;

    vec3 corridor = vec3(0.0);
    const int N_ARCHES = 18;
    for (int i = 0; i < N_ARCHES; i++) {
        float fi = float(i);
        float z = (fi + 1.0) * spacing - zOffset + 0.35;
        vec2 proj = pScreen * z;

        // Subtle lateral sway & arch scale
        float archW = 0.56 + 0.04 * sin(z * 1.8 - tLoop);
        float dArch = sdRoundedArch(proj + vec2(0.0, 0.12), archW, 0.72);
        float fw = max(fwidth(dArch), 0.003);

        float thickness = 0.016 * z;
        float core = 1.0 - smoothstep(thickness - fw, thickness + fw * 1.5, dArch);
        float halo = exp(-dArch * (18.0 / max(z * 0.45, 0.4))) * 0.38 * uGlow;

        float waveIdx = 0.5 + 0.5 * sin(z * 2.6 - tLoop * 3.0);
        float audioBoost = 1.0 + 1.4 * low * waveIdx + 1.1 * mid * (1.0 - waveIdx);

        vec3 cyan = vec3(0.06, 0.88, 1.0);
        vec3 sapphire = vec3(0.14, 0.36, 1.0);
        vec3 magenta = vec3(0.96, 0.20, 0.78);
        vec3 archCol = mix(cyan, sapphire, smoothstep(0.0, 0.55, waveIdx));
        archCol = mix(archCol, magenta, smoothstep(0.45, 1.0, waveIdx));

        float fog = exp(-z * uFogDensity * 0.52);
        corridor += archCol * (core + halo) * audioBoost * fog;
    }

    // Horizon & wet floor sheen + hyperbolic perimeter shimmer
    float horizonGlow = exp(-abs(uv.y) * 18.0) * (0.35 + 0.7 * low);
    vec3 skyBg = mix(vec3(0.01, 0.02, 0.06), vec3(0.04, 0.12, 0.28), horizonGlow);
    float reflAtten = mix(1.0, 0.62 - 0.22 * uReflectBlur, isFloor);

    vec3 col = skyBg + corridor * reflAtten * (0.65 + 0.55 * uGlow);
    col += vec3(0.28, 0.75, 1.0) * geoShimmer * smoothstep(0.25, 0.95, length(uv)) * 0.55;
    col += vec3(0.15, 0.55, 1.0) * horizonGlow * 0.5;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
