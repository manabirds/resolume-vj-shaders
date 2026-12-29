/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "3-Band Audio-Reactive Polar Oscilloscope Standing-Wave Rings with 2.5D Analytical Normals and Logo Safe Zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5, "LABEL": "Wave Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0, "LABEL": "Ring Scale" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.72, "LABEL": "Center Safe Gap" },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 7.0, "MIN": 2.0, "MAX": 20.0, "LABEL": "Harmonic Order" },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18, "LABEL": "Wave Amplitude" },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio Low" },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio Mid" },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio High" },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true, "LABEL": "Layer3 Alpha" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float low = shapedFft(max(uAudioLow, audioBass));
    float mid = shapedFft(max(uAudioMid, audioMed));
    float high = shapedFft(max(uAudioHigh, audioHigh));

    float r = length(uv) * uScale;
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.05, r);
    if (safeMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, uAlphaMode ? 0.0 : 1.0);
        return;
    }

    float theta = atan(uv.y, uv.x + 1e-6);
    float speedMul = floor(uSpeed * 2.0 + 0.5);
    float harmBase = floor(uHarmonic + 0.5);

    vec3 lightPos = vec3(0.65 * cos(loopT), 0.65 * sin(loopT), 0.75);
    vec3 viewDir = normalize(vec3(-uv.x, -uv.y, 1.2));

    const int NUM_RINGS = 6;
    vec3 accumCol = vec3(0.0);

    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i);
        float bandEnergy = (i < 2) ? low : ((i < 4) ? mid : high);
        float r0 = gap + 0.065 + fi * 0.062;
        float harm = harmBase + fi * 2.0;
        float phaseShift = loopT * speedMul * (1.0 + 0.5 * mod(fi, 2.0));
        float amp = uWaveAmp * (0.45 + 1.35 * bandEnergy);

        float wave = sin(harm * theta + phaseShift);
        float dWaveCos = harm * cos(harm * theta + phaseShift) * amp / max(r, 1e-4);
        float sdf = r - (r0 + amp * wave);
        float echoSdf = r - (r0 + amp * 0.75 * sin(harm * theta + phaseShift - 0.55));

        vec2 grad = vec2(cos(theta) + sin(theta) * dWaveCos, sin(theta) - cos(theta) * dWaveCos);
        float slope = -sdf * 26.0 * exp(-abs(sdf) * 28.0);
        vec3 n3d = normalize(vec3(grad * slope, 1.0));

        vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
        vec3 halfVec = normalize(lDir + viewDir);
        float fresnel = pow(1.0 - max(dot(n3d, viewDir), 0.0), 3.0);
        float spec = pow(max(dot(n3d, halfVec), 0.0), 28.0);

        float aa = max(fwidth(sdf), 1e-4);
        float coreLine = 1.0 - smoothstep(0.002, 0.007 + aa * 1.5, abs(sdf));
        float echoLine = (1.0 - smoothstep(0.001, 0.005 + aa * 1.5, abs(echoSdf))) * 0.32;
        float ringGlow = exp(-abs(sdf) * 42.0) * (0.55 + 0.9 * bandEnergy);

        vec3 ringTint = mix(vec3(0.14, 0.88, 1.00), vec3(0.18, 0.42, 0.98), fi / 5.0);
        ringTint = mix(ringTint, vec3(0.82, 0.28, 0.98), smoothstep(3.0, 5.0, fi));

        vec3 ringLight = ringTint * (ringGlow * uGlow + fresnel * 0.65) + vec3(0.98, 0.99, 1.00) * (coreLine + echoLine + spec * 0.75);
        accumCol += ringLight;
    }

    vec3 col = accumCol * safeMask;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
