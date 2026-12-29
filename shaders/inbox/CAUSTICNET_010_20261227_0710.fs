/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep-sea dual-layer 3D optical caustic network with volumetric depth fog, RGB prism dispersion, and segmented DMX rail chase highlights.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash21Caustic(vec2 p) {
    p = fract(p * vec2(234.17, 719.43));
    p += dot(p, p + 31.7);
    return fract(p.x * p.y);
}

float waveInterference(vec2 p, float tAnim, float drift) {
    float acc = 0.0;
    const int WAVES = 7;
    for (int i = 0; i < WAVES; i++) {
        float fi = float(i);
        float ang = fi * 0.8975979 + 0.35;
        vec2 dir = vec2(cos(ang), sin(ang));
        float freq = 1.15 + fi * 0.27;
        float phase = tAnim * (1.0 + mod(fi, 3.0)) + drift * (0.4 + 0.18 * fi);
        float s = sin(dot(p, dir) * freq + phase);
        float c = cos(dot(p, vec2(-dir.y, dir.x)) * (freq * 0.75) - phase);
        acc += (s + 0.55 * c) / (1.0 + fi * 0.22);
    }
    return acc * 0.28;
}

float causticIntensity(vec2 p, float tAnim, float drift, float focusExp) {
    float ridge = waveInterference(p, tAnim, drift);
    float core = pow(1.0 / (abs(ridge) + 0.04), focusExp);
    return core * 0.028;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * 2.0 + 0.5));
    float tAnim = loop8 * speedMul;
    float drift = med * 1.8;
    float focusExp = clamp(uFocus + bass * 0.55, 0.5, 3.2);

    float depth1 = max(0.58 - uv.y * 0.44, 0.16);
    float depth2 = max(0.84 - uv.y * 0.32, 0.22);
    vec2 plane1 = vec2(uv.x, uv.y * 0.85 - 0.10) / depth1 * uScale;
    vec2 plane2 = vec2(uv.x * 1.18 + 0.35, uv.y * 0.72 + 0.15) / depth2 * (uScale * 0.72);

    float disp = uDispersion * (1.0 + high * 1.65);
    vec2 dispVec = normalize(vec2(uv.x, uv.y - 0.4) + vec2(1e-4, 1e-4)) * disp * uScale;

    vec3 cLayer1;
    cLayer1.r = causticIntensity(plane1 - dispVec, tAnim, drift, focusExp);
    cLayer1.g = causticIntensity(plane1, tAnim, drift, focusExp);
    cLayer1.b = causticIntensity(plane1 + dispVec, tAnim, drift, focusExp);

    vec3 cLayer2;
    cLayer2.r = causticIntensity(plane2 - dispVec * 0.7, -tAnim, drift * 0.8, focusExp * 0.92);
    cLayer2.g = causticIntensity(plane2, -tAnim, drift * 0.8, focusExp * 0.92);
    cLayer2.b = causticIntensity(plane2 + dispVec * 0.7, -tAnim, drift * 0.8, focusExp * 0.92);

    vec2 railCoord = plane1 * 1.35;
    vec2 cellId = floor(railCoord);
    vec2 cellLocal = fract(railCoord);
    float cellHash = hash21Caustic(cellId);
    float stepTick = floor(fract(TIME * 0.125 * speedMul * 3.0) * 16.0) / 16.0;
    float dmxPulse = smoothstep(0.68, 0.99, sin((cellHash + stepTick + cellId.x * 0.09) * 6.2831853) * 0.5 + 0.5);
    float railEdge = exp(-pow(min(abs(cellLocal.x - 0.5), abs(cellLocal.y - 0.5)) * 7.5, 2.0));
    float dmxBloom = dmxPulse * (railEdge * 0.85 + 0.25 * exp(-length(cellLocal - 0.5) * 3.2));

    float fogFactor = exp(-depth1 * 0.72);
    vec3 abyssBg = mix(vec3(0.005, 0.022, 0.055), vec3(0.018, 0.095, 0.175), smoothstep(-0.55, 0.55, uv.y));
    float godRay = pow(max(0.0, 0.5 + 0.5 * sin(uv.x * 6.5 + sin(tAnim) * 0.8 + uv.y * 2.2)), 4.0) * smoothstep(-0.3, 0.5, uv.y);

    vec3 causticTint1 = vec3(0.28, 0.88, 1.0) * cLayer1 * fogFactor;
    vec3 causticTint2 = vec3(0.18, 0.58, 0.96) * cLayer2 * exp(-depth2 * 0.65) * 0.75;
    vec3 dmxRailCol = mix(vec3(0.22, 0.95, 0.88), vec3(0.65, 0.88, 1.0), cellHash) * dmxBloom * (cLayer1.g + 0.12) * (0.45 + high * 1.1);

    vec3 col = abyssBg + vec3(0.04, 0.16, 0.26) * godRay * (0.6 + bass * 0.8);
    col += (causticTint1 + causticTint2 + dmxRailCol) * uGlow * (1.0 + bass * 0.65);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;

    gl_FragColor = vec4(col, alpha);
}
