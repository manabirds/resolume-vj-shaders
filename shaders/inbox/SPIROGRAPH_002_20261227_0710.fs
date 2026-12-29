/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Nested epitrochoid and hypotrochoid spirograph halo with dual Z-parallax interference planes, 3-wavelength RGB chromatic dispersion, and center safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col) {
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

float trochoidChannel(float r, float theta, float rBase, float amp1, float amp2, float k, float ph, float fw) {
    float rCurve = rBase + amp1 * cos(k * theta + ph) + amp2 * cos((k + 2.0) * theta - ph * 1.5);
    float dfdt = -amp1 * k * sin(k * theta + ph) - amp2 * (k + 2.0) * sin((k + 2.0) * theta - ph * 1.5);
    float grad = sqrt(1.0 + (dfdt * dfdt) / max(r * r, 0.02));
    float d = abs(r - rCurve) / grad;
    float line = 1.0 - smoothstep(0.005, 0.005 + fw * 1.9, d);
    float glow = exp(-d * 34.0) * 0.42;
    return line + glow;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = shapedFft(audioBass) * uAudioGain;
    float med  = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float safeGap = max(uCenterGap, 0.35);
    float rOrigin = length(uv);
    float safeMask = smoothstep(safeGap * 0.94, safeGap * 1.06, rOrigin);

    float k = floor(uHarmonicRatio + 0.5);
    float fwBase = max(fwidth(rOrigin), 0.0015) * (1.0 + 0.45 * high);
    vec3 col = vec3(0.0);

    const int PLANES = 2;
    for (int i = 0; i < PLANES; i++) {
        float fi = float(i);
        float zDepth = 1.0 + fi * 0.42;
        float depthFog = exp(-zDepth * 0.38);
        vec2 parallaxOff = 0.035 * fi * vec2(cos(loopPhase), sin(loopPhase));
        vec2 p = (uv + parallaxOff) * zDepth * uScale;

        float r = length(p);
        float theta = atan(p.y, p.x + 1e-6);
        float drift = loopPhase * (1.0 - 2.0 * fi) + med * 1.4;
        float rBase = safeGap + 0.19 + 0.07 * bass * sin(loopPhase);
        float disp = 0.038 * uDispersion * (1.0 + 0.5 * fi);

        float cR = trochoidChannel(r, theta - disp, rBase, 0.085, 0.038, k, drift, fwBase);
        float cG = trochoidChannel(r, theta,        rBase, 0.085, 0.038, k, drift, fwBase);
        float cB = trochoidChannel(r, theta + disp, rBase, 0.085, 0.038, k, drift, fwBase);

        vec3 thinFilm = 0.55 + 0.45 * cos(vec3(0.0, 2.094, 4.188) + r * 14.0 - drift);
        vec3 planeCol = vec3(cR, cG, cB) * thinFilm * depthFog * uGlow;
        col += planeCol;
    }

    col *= safeMask;
    col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.78);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
