/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Multi-source squared standing-wave interference quantized on diamond-square lattice with hyperbolic circle-inversion folding [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 }
  ]
}*/
const float TAU = 6.28318530718;
const int SOURCES = 5;

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float standingWaveSum(vec2 p, float freq, float radialExpand, float cyc) {
    float sumVal = 0.0;
    for (int i = 0; i < SOURCES; i++) {
        float ang = (float(i) / float(SOURCES)) * TAU + cyc * 0.5;
        vec2 src = vec2(cos(ang), sin(ang)) * radialExpand;
        float dist = length(p - src);
        sumVal += sin(dist * freq - cyc * 2.0);
    }
    sumVal /= float(SOURCES);
    return sumVal * sumVal;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = shapedFft(audioBass) * uAudioGain;
    float mid = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float safeGap = clamp(uCenterGap, 0.35, 0.78);
    float rad = length(uv);
    float centerMask = smoothstep(safeGap - 0.02, safeGap + 0.06, rad);

    float cyc = TIME * (TAU / 8.0);
    vec2 rotUv = rot2(0.785398 + cyc * 0.25 * uSpeed) * uv;

    // Hyperbolic circle-inversion folding with safe dot-product guard
    float invDenom = max(dot(rotUv, rotUv), 1e-4);
    vec2 invUv = rotUv / invDenom;
    vec2 foldP = mix(rotUv, invUv * 0.45, 0.55);

    float cellScale = uScale;
    vec2 gridCoord = foldP * cellScale;
    vec2 cellId = floor(gridCoord + 0.5);
    vec2 cellLocal = fract(gridCoord + 0.5) - 0.5;
    vec2 quantP = cellId / cellScale;

    float collapse = clamp(uCellCollapse + mid * 0.35, 0.0, 1.0);
    vec2 sampleP = mix(foldP, quantP, collapse);
    float waveExpand = 0.55 + 0.18 * sin(cyc) + bass * 0.35;

    float ampR = standingWaveSum(sampleP + vec2(0.012 * (0.3 + high), 0.0), 14.0, waveExpand, cyc);
    float ampG = standingWaveSum(sampleP, 14.0, waveExpand, cyc);
    float ampB = standingWaveSum(sampleP - vec2(0.012 * (0.3 + high), 0.0), 14.0, waveExpand, cyc);

    float boxDist = max(abs(cellLocal.x), abs(cellLocal.y));
    float borderDist = abs(boxDist - 0.44);
    float aa = max(fwidth(boxDist), 0.015);
    float gridBorder = smoothstep(0.05 + aa, 0.005, borderDist);
    float geodesicShimmer = exp(-abs(rad - 0.68) * 18.0) * (0.4 + high * 1.1);

    vec3 waveCol = vec3(ampR, ampG, ampB);
    vec3 neonPalette = mix(vec3(0.08, 0.85, 0.98), vec3(0.96, 0.22, 0.86), 0.5 + 0.5 * sin(length(sampleP) * 4.0 - cyc));
    vec3 col = waveCol * neonPalette * (1.1 + uGlow * 0.85);
    col += neonPalette * gridBorder * ampG * (0.55 + high * 0.8);
    col += vec3(0.35, 0.92, 1.0) * geodesicShimmer * (0.4 + ampG);

    float edgeVignette = smoothstep(1.18, 0.58, rad);
    col *= centerMask * edgeVignette;

    vec3 reinhard = (1.0 - exp(-col * 1.3));
    col = mix(acesApprox(col), reinhard, 0.2);
    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
