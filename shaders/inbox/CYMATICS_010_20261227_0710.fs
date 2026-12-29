/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular drumhead Bessel standing-wave cymatic nodal filaments with quantized DMX perimeter pixel chase, core+halo bloom, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash21Cym(vec2 p) {
    p = fract(p * vec2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return fract(p.x * p.y);
}

float besselAsymp(float z, float order) {
    float safeZ = max(z, 0.55);
    float amp = sqrt(0.63661977 / safeZ);
    return amp * cos(z - order * 1.57079633 - 0.78539816);
}

vec3 cymaticPalette(float t) {
    vec3 a = vec3(0.18, 0.46, 0.78);
    vec3 b = vec3(0.32, 0.42, 0.45);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.05, 0.28, 0.62);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedStep = max(1.0, floor(uSpeed * 2.0 + 0.5));
    float animAngle = loop8 * speedStep;

    float gap = max(uCenterGap, 0.35);
    float innerMask = smoothstep(gap, gap + 0.038, r);
    float outerBound = max(gap + 0.20, 0.52);
    float outerMask = 1.0 - smoothstep(outerBound, outerBound + 0.06, r);
    float drumZone = innerMask * outerMask;

    float rNorm = max(r - gap * 0.75, 0.02);
    float waveSum = 0.0;
    float harmonicTint = 0.0;

    const int MODES = 5;
    for (int m = 0; m < MODES; m++) {
        float fm = float(m);
        float order = floor(uAngularOrder + 0.5) + fm * 2.0 - 2.0;
        float k = (uRadialFreq + fm * 3.15) * (1.0 + bass * 0.24);
        float phi = animAngle * (1.0 + mod(fm, 2.0)) * (mod(fm, 2.0) < 0.5 ? 1.0 : -1.0) + med * 1.45;
        float jVal = besselAsymp(k * rNorm, order);
        float modeWeight = 1.0 / (1.0 + fm * 0.38);
        float term = jVal * cos(order * theta + phi) * modeWeight;
        waveSum += term;
        harmonicTint += abs(term) * (fm * 0.22);
    }

    float gradNorm = max(fwidth(waveSum), 1e-4);
    float nodalDist = abs(waveSum) / gradNorm;
    float filamentCore = exp(-nodalDist * nodalDist * 1.45);
    float filamentHalo = exp(-nodalDist * 0.42) * 0.55;

    float thetaNorm = fract(theta / 6.2831853 + 0.5);
    float cellTheta = floor(thetaNorm * 48.0);
    float railBand = floor(clamp((r - gap) / max(outerBound - gap, 0.05), 0.0, 0.999) * 5.0);
    float cellFrac = fract(thetaNorm * 48.0);
    float railFrac = fract(clamp((r - gap) / max(outerBound - gap, 0.05), 0.0, 0.999) * 5.0);

    float cellSeed = hash21Cym(vec2(cellTheta, railBand + 7.0));
    float chaseTick = floor(fract(TIME * 0.125 * speedStep * 2.0) * 24.0) / 24.0;
    float chaseWave = fract(cellTheta / 48.0 - chaseTick + cellSeed * 0.35);
    float dmxGate = smoothstep(0.62, 0.98, sin(chaseWave * 6.2831853) * 0.5 + 0.5);
    float segBox = smoothstep(0.08, 0.24, cellFrac) * (1.0 - smoothstep(0.76, 0.92, cellFrac));
    float railCore = exp(-pow(abs(railFrac - 0.5) * 3.8, 2.0));
    float dmxChase = dmxGate * segBox * (railCore * 1.15 + 0.32 * exp(-abs(railFrac - 0.5) * 2.2));

    float perimeterDist = abs(r - (gap + 0.018));
    float rimRing = exp(-perimeterDist * perimeterDist * 2600.0) * (0.55 + 0.45 * dmxGate * segBox);

    vec3 baseTint = cymaticPalette(harmonicTint + r * 0.45 + high * 0.2);
    vec3 coreCol = mix(baseTint, vec3(0.86, 0.97, 1.0), filamentCore * 0.72);
    vec3 dmxCol = mix(vec3(0.12, 0.85, 1.0), vec3(0.82, 0.35, 1.0), cellSeed);

    vec3 col = vec3(0.0);
    col += (coreCol * filamentCore + baseTint * filamentHalo) * drumZone * uGlow;
    col += dmxCol * dmxChase * drumZone * (0.48 + 0.95 * high) * uGlow;
    col += vec3(0.45, 0.92, 1.0) * rimRing * innerMask * (0.65 + bass * 0.85) * uGlow;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);

    gl_FragColor = vec4(col, alpha);
}
