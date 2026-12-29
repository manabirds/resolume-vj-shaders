/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Clifford strange attractor analytical density filaments with hexagonal lattice folding, cell-hash sparsity, and diagonal luminous phase wave.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5 },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

vec4 hexLatticeFold(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = p - gv;
    float edge = max(abs(gv.x), dot(abs(gv), normalize(r)));
    return vec4(gv, id.x + id.y * 1.37, 0.5 - edge);
}

vec3 cliffordFilaments(vec2 uv, float loopT, float bass, float med, float high) {
    float a = uParamA + 0.22 * sin(loopT) + 0.14 * bass;
    float b = uParamB + 0.20 * cos(loopT * 2.0) - 0.12 * med;
    float c = -0.65 + 0.24 * sin(loopT + 1.1);
    float d = 0.85 + 0.18 * cos(loopT - 0.7);

    vec2 basePos = uv * uScale;
    basePos = rot2(0.18 * sin(loopT) + med * 0.35) * basePos;

    vec4 hex = hexLatticeFold(basePos * 1.35);
    float cellRand = hash21(vec2(hex.z, hex.z * 0.618));
    float sparsity = smoothstep(0.22, 0.78, cellRand);

    float diagWave = 0.5 + 0.5 * sin(dot(uv, normalize(vec2(1.0, 0.62))) * 6.5 - loopT * 3.0);
    float waveMask = pow(diagWave, 2.2);

    vec2 p = mix(basePos, hex.xy * 2.4 + basePos * 0.45, 0.42 + 0.18 * waveMask);
    vec2 trapOrigin = vec2(0.35 * sin(loopT), 0.35 * cos(loopT));

    float accum = 0.0;
    float caustic = 0.0;
    float minTrap = 1e4;

    const int ITER = 14;
    for (int i = 0; i < ITER; i++) {
        vec2 nextP = vec2(
            sin(a * p.y) + c * cos(a * p.x),
            sin(b * p.x) + d * cos(b * p.y)
        );
        float stepDist = length(nextP - trapOrigin);
        float fw = max(fwidth(stepDist), 0.0025);
        float filament = exp(-abs(stepDist - 0.85) / (0.045 + fw * 1.5));
        float weight = exp(-float(i) * 0.09);

        accum += filament * weight * (0.45 + 0.55 * sparsity);
        caustic += exp(-abs(dot(nextP, p)) * 4.2) * weight;
        minTrap = min(minTrap, length(nextP - p));
        p = nextP;
    }

    float ridge = smoothstep(0.22, 0.02, minTrap);
    float hexSeam = smoothstep(0.06, 0.005, abs(hex.w)) * (0.35 + 0.65 * waveMask) * sparsity;
    float energy = (accum * 0.52 + ridge * 0.65 + hexSeam * 0.45) * (0.65 + 0.85 * bass);

    vec3 deepCol = vec3(0.04, 0.24, 0.72);
    vec3 midCol = vec3(0.08, 0.82, 0.96);
    vec3 hotCol = vec3(1.0, 0.76, 0.38);

    vec3 col = mix(deepCol, midCol, clamp(energy * 0.85, 0.0, 1.0));
    col = mix(col, hotCol, smoothstep(0.75, 1.9, energy + caustic * 0.25));
    col += vec3(0.75, 0.92, 1.0) * caustic * (0.18 + 0.95 * high) * waveMask;
    return col * energy * (0.6 + 0.9 * uGlow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    vec3 col = cliffordFilaments(uv, loopT, bass, med, high);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
