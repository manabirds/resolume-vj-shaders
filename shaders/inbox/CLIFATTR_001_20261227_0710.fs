/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Clifford Strange Attractor Analytical Density Filaments with Polar Logarithmic Spiral Symmetry [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5, "LABEL": "Loop Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.6, "MAX": 3.5, "LABEL": "Attractor Scale" },
    { "NAME": "uParamA", "TYPE": "float", "DEFAULT": 1.7, "MIN": -2.5, "MAX": 2.5, "LABEL": "Param A" },
    { "NAME": "uParamB", "TYPE": "float", "DEFAULT": 1.5, "MIN": -2.5, "MAX": 2.5, "LABEL": "Param B" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0, "LABEL": "Audio Gain" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

mat2 rot2d(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

vec2 cliffordStep(vec2 p, float a, float b, float c, float d) {
    return vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float theta = atan(uv.y, uv.x + 1e-6);

    float ripple = 0.045 * bass * sin(16.0 * r - loopT * 2.0);
    float rWarp = max(r + ripple, 1e-4);
    float logR = log(rWarp);

    float spiralA = theta + 0.55 * logR + loopT * floor(uSpeed * 2.0 + 0.5) * 0.5 + 0.35 * med;
    float spiralB = theta - 0.55 * logR - loopT * 0.5 - 0.25 * med;
    float symAngle = mod(spiralA, 1.25663706) - 0.62831853;
    float counterInterf = 0.5 + 0.5 * cos(5.0 * spiralB + 7.0 * logR);

    vec2 p = vec2(cos(symAngle), sin(symAngle)) * rWarp * uScale;
    p *= rot2d(0.25 * sin(loopT) + 0.4 * med);

    float a = uParamA + 0.22 * sin(loopT) + 0.25 * bass;
    float b = uParamB + 0.20 * cos(loopT) - 0.18 * med;
    float c = -1.15 + 0.18 * cos(loopT * 2.0);
    float d = -1.45 + 0.16 * sin(loopT * 2.0) + 0.20 * bass;

    const int ITER = 14;
    float density = 0.0;
    float filamentTrap = 1e5;
    float causticAccum = 0.0;
    vec2 orbit = p;

    for (int i = 0; i < ITER; i++) {
        orbit = cliffordStep(orbit, a, b, c, d);
        float fi = float(i) / float(ITER);
        float radialTrap = abs(length(orbit) - (0.85 + 0.45 * sin(fi * 6.2831853 + loopT)));
        float arcTrap = abs(sin(orbit.x * 1.4 + orbit.y * 1.1));
        float dStep = min(radialTrap, arcTrap * 0.65);

        filamentTrap = min(filamentTrap, dStep);
        density += exp(-dStep * 8.5) * (1.0 - fi * 0.45);
        causticAccum += exp(-abs(orbit.x - orbit.y) * 10.0) * (0.3 + 0.7 * high);
    }

    float aa = max(fwidth(filamentTrap), 1e-4);
    float crispLine = 1.0 - smoothstep(0.0, 0.035 + aa * 1.5, filamentTrap);
    float halo = pow(clamp(density * 0.22, 0.0, 1.5), 1.35) * (0.7 + 0.6 * counterInterf);

    vec3 colDeep = vec3(0.07, 0.22, 0.75);
    vec3 colCyan = vec3(0.12, 0.85, 0.98);
    vec3 colRose = vec3(0.95, 0.32, 0.78);
    vec3 colCore = vec3(0.98, 0.96, 1.00);

    vec3 col = mix(colDeep, colCyan, clamp(halo * 1.2, 0.0, 1.0));
    col = mix(col, colRose, smoothstep(0.35, 0.95, counterInterf) * 0.65);
    col = col * (halo * uGlow * (1.0 + 0.65 * bass)) + colCore * crispLine * (0.75 + 0.9 * uGlow);
    col += vec3(0.55, 0.90, 1.00) * causticAccum * 0.14 * (0.4 + high);

    col *= smoothstep(0.04, 0.22, r);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
