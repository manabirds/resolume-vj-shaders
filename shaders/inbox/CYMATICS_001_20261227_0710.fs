/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Circular Membrane Bessel Cymatics Standing-Wave Nodal Filaments with Polar Spiral Twist and Logo Safe Zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5, "LABEL": "Wave Speed" },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0, "LABEL": "Radial Frequency" },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0, "LABEL": "Angular Order" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70, "LABEL": "Center Safe Gap" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0, "LABEL": "Audio Gain" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

float besselAsymptotic(float n, float x) {
    float safeX = max(x, 0.45);
    float env = sqrt(0.63661977 / safeX);
    float nearZero = smoothstep(0.0, 1.2 + n * 0.15, x);
    return mix(cos(x * 0.7), env * cos(safeX - n * 1.5707963 - 0.78539816), nearZero);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float bass = shapedFft(audioBass) * uAudioGain;
    float med = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float safeGap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(safeGap, safeGap + 0.07, r);
    if (safeMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 0.0);
        return;
    }

    float theta = atan(uv.y, uv.x + 1e-6);
    float beatRipple = 0.04 * bass * sin(18.0 * r - loopT * 2.0);
    float rRipple = max(r + beatRipple, 1e-4);
    float logR = log(rRipple);

    float spiralPhase = 0.45 * logR + loopT * floor(uSpeed * 2.0 + 0.5) * 0.5;
    float counterInterf = cos(uAngularOrder * (theta - 0.35 * logR) - loopT);

    const int MODES = 5;
    float field = 0.0;
    float overtone = 0.0;

    for (int i = 0; i < MODES; i++) {
        float fi = float(i);
        float n = floor(uAngularOrder + 0.5) + fi * 2.0;
        float k = (uRadialFreq + fi * 3.5) * (1.0 + 0.14 * bass);
        float phi = spiralPhase * (1.0 + 0.25 * fi) + med * (1.4 - fi * 0.2);

        float jVal = besselAsymptotic(n, k * rRipple);
        float modeWeight = 1.0 / (1.0 + fi * 0.45);
        float term = jVal * cos(n * theta + phi + 0.4 * counterInterf);

        field += term * modeWeight;
        overtone += abs(jVal * sin(n * 2.0 * theta - phi)) * (0.25 + high) * modeWeight;
    }

    float grad = max(fwidth(field), 1e-4);
    float dNodal = abs(field) / grad;

    float filament = 1.0 - smoothstep(0.6, 2.2, dNodal);
    float glowBand = exp(-abs(field) * 6.5) * (0.8 + 0.5 * bass);
    float shimmer = pow(clamp(overtone * 0.55, 0.0, 1.5), 1.6) * (0.35 + 0.9 * high);

    vec3 colTeal = vec3(0.08, 0.88, 0.82);
    vec3 colAzure = vec3(0.18, 0.52, 1.00);
    vec3 colGold = vec3(0.98, 0.82, 0.48);
    vec3 colCore = vec3(0.96, 0.99, 1.00);

    vec3 col = mix(colAzure, colTeal, 0.5 + 0.5 * counterInterf);
    col = mix(col, colGold, clamp(shimmer * 0.7, 0.0, 0.65));
    col = col * (glowBand * uGlow) + colCore * filament * (0.85 + 0.65 * uGlow) + colGold * shimmer * 0.35;
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
