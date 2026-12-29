/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vertical fluted ribbed glass refracting dual-layer Z-parallax iridescent optical interference planes with 3-wavelength RGB chromatic dispersion and soft depth fog",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 cosineIridescent(float t) {
    vec3 a = vec3(0.42, 0.40, 0.52);
    vec3 b = vec3(0.48, 0.45, 0.48);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.00, 0.28, 0.62);
    return a + b * cos(6.28318530718 * (c * t + d));
}

float interferencePlane(vec2 p, float phase, float freq) {
    float w1 = sin(p.x * freq + sin(p.y * 2.4 + phase));
    float w2 = cos(p.y * (freq * 0.85) - cos(p.x * 1.9 - phase));
    return 0.5 + 0.5 * sin((w1 + w2) * 1.8 + phase);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float mid  = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5);

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float tFlow = cyc * gate + 0.7 * sin(cyc) * uSpeed;

    float ribCoord = uv.x * uRibs;
    float ribLocal = fract(ribCoord) * 2.0 - 1.0;
    float cylZ = sqrt(max(1.0 - ribLocal * ribLocal, 0.02));
    vec2 lensNormal = vec2(ribLocal, 0.12 * sin(uv.y * 3.0 + tFlow));

    float dispAmp = 0.028 * uIridescence * (1.0 + 0.9 * mid);
    vec2 refrBase = uv - lensNormal * uRefraction * (1.0 + 0.45 * mid);

    vec2 frontR = refrBase + vec2(dispAmp, 0.0);
    vec2 frontG = refrBase;
    vec2 frontB = refrBase - vec2(dispAmp, 0.0);

    vec3 frontVal = vec3(
        interferencePlane(frontR, tFlow, 3.2),
        interferencePlane(frontG, tFlow, 3.2),
        interferencePlane(frontB, tFlow, 3.2)
    );
    vec3 frontCol = vec3(
        cosineIridescent(frontVal.r * uIridescence + 0.12 * sin(cyc)).r,
        cosineIridescent(frontVal.g * uIridescence + 0.12 * sin(cyc)).g,
        cosineIridescent(frontVal.b * uIridescence + 0.12 * sin(cyc)).b
    );

    vec2 parallaxShift = vec2(0.18 * cos(cyc * gate), 0.14 * sin(cyc * gate)) * uSpeed;
    vec2 rearUV = (uv - lensNormal * (uRefraction * 1.85)) * 0.65 + parallaxShift;
    float rearField = interferencePlane(rearUV, -tFlow, 2.2);
    vec3 rearCol = cosineIridescent(rearField * uIridescence + 0.45) * 0.75;

    float depthFog = smoothstep(0.1, 0.95, 0.35 + 0.45 * cylZ);
    vec3 fogColor = vec3(0.03, 0.05, 0.14);
    vec3 layered = mix(mix(fogColor, rearCol, depthFog), frontCol, 0.58 + 0.25 * cylZ);

    float glassSpec = pow(max(cylZ, 0.0), 14.0) * (0.28 + 0.75 * mid);
    float ribSeam = exp(-abs(abs(ribLocal) - 1.0) * 14.0);
    vec3 col = layered * (0.75 + 0.45 * bass) + vec3(0.75, 0.92, 1.0) * glassSpec;
    col = mix(col, col * 0.55, ribSeam * 0.45);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
