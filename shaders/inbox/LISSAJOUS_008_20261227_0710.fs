/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with dual-layer Z-parallax optical interference, RGB dispersion, and multi-phase afterglow trails.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float sdSegLiss(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
    return length(pa - ba * h);
}

vec2 lissPoint(float t, float freqA, float freqB, float delta, float amp) {
    return vec2(sin(freqA * t + delta), sin(freqB * t)) * amp;
}

vec3 evalLissPlane(vec2 p, float freqA, float freqB, float delta, float amp, float glowRad, float dispOffset) {
    float minDR = 1e4;
    float minDG = 1e4;
    float minDB = 1e4;
    vec2 disp = vec2(dispOffset, -dispOffset * 0.65);

    vec2 prev = lissPoint(0.0, freqA, freqB, delta, amp);
    for (int i = 1; i <= 48; i++) {
        float t = float(i) * (6.2831853 / 48.0);
        vec2 curr = lissPoint(t, freqA, freqB, delta, amp);
        minDR = min(minDR, sdSegLiss(p - disp, prev, curr));
        minDG = min(minDG, sdSegLiss(p, prev, curr));
        minDB = min(minDB, sdSegLiss(p + disp, prev, curr));
        prev = curr;
    }

    vec3 dVec = vec3(minDR, minDG, minDB);
    vec3 core = exp(-pow(dVec / max(glowRad, 1e-4), vec3(2.0)));
    vec3 halo = exp(-dVec / max(glowRad * 3.8, 1e-4)) * 0.35;
    return core + halo;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float midPulse = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highTint = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * 1.5 + 0.5));
    float tAnim = loop8 * speedMul;

    float fA = floor(uFreqA + 0.5);
    float fB = floor(uFreqB + 0.5);
    float disp = 0.0045 + 0.0085 * midPulse;

    vec3 col = vec3(0.0);
    for (int trail = 0; trail < 3; trail++) {
        float ft = float(trail);
        float trailFade = pow(0.56, ft);
        float deltaFront = tAnim - ft * 0.22;
        float deltaBack = -tAnim * 0.5 - ft * 0.26 + 0.785;

        vec3 frontPlane = evalLissPlane(uv, fA, fB, deltaFront, 0.41, uGlow, disp);
        vec2 uvZ2 = (uv - vec2(0.02, -0.015)) * 1.32;
        float fogZ2 = exp(-0.48 * (1.0 + length(uvZ2)));
        vec3 backPlane = evalLissPlane(uvZ2, fA, fB, deltaBack, 0.41, uGlow * 1.15, disp * 1.4) * fogZ2;

        vec3 tintFront = mix(vec3(0.08, 0.92, 1.0), vec3(0.92, 1.0, 0.98), clamp(frontPlane.g * 0.65 + midPulse * 0.5, 0.0, 1.0));
        vec3 tintBack = mix(vec3(0.12, 1.0, 0.64), vec3(0.32, 0.78, 1.0), highTint);

        float crossGlow = dot(frontPlane, backPlane) * (0.85 + 2.2 * midPulse);
        col += (frontPlane * tintFront + backPlane * tintBack * 0.68 + vec3(0.85, 1.0, 0.96) * crossGlow) * trailFade;
    }

    col *= (0.95 + 0.85 * midPulse);
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }

    gl_FragColor = vec4(col, alpha);
}
