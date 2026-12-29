/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric kinetic stage lighting bar rig with dual-layer Z-parallax optical interference planes, RGB dispersion, strobe chase, and depth fog.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 },
        { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 },
        { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 },
        { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
    ]
}*/
float sdBarCapsule(vec2 p, vec2 a, vec2 b, float r) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h) - r;
}

float evalInterferencePlane(vec2 p, float zDepth, float t) {
    vec2 q = p * zDepth;
    float w = sin(q.x * 9.0 + t * 1.4) * cos(q.y * 7.0 - t * 1.1);
    return pow(clamp(0.5 + 0.5 * w, 0.0, 1.0), 3.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);

    float loopPhase = TIME * 0.78539816;
    float t = TIME * uSpeed;
    float highAudio = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

    vec3 accum = vec3(0.0);
    float rigCount = max(uBarCount, 1.0);

    for (int i = 0; i < 12; i++) {
        if (float(i) < uBarCount) {
            float fi = float(i);
            float normIdx = fi / max(rigCount - 1.0, 1.0);
            float baseX = (0.12 + normIdx * 0.72) * uSpread;
            float slideY = 0.28 * sin(t * 1.35 + fi * 0.75 + loopPhase);
            float tilt = 0.35 * sin(t * 0.9 + fi * 1.1);

            vec2 center = vec2(baseX, slideY);
            vec2 dir = vec2(sin(tilt), cos(tilt)) * 0.16;
            float d = sdBarCapsule(p, center - dir, center + dir, 0.008);

            float chaseDuty = smoothstep(0.65 - uStrobe * 0.55, 0.98, 0.5 + 0.5 * sin(t * 4.5 - fi * 0.85));
            float strobeAmp = mix(1.0, chaseDuty, uStrobe) + highAudio * 1.65;

            float core = exp(-max(d, 0.0) * 140.0);
            float halo = exp(-max(d, 0.0) * 16.0);
            vec3 barTint = mix(vec3(0.08, 0.86, 1.0), vec3(1.0, 0.68, 0.18), mod(fi, 2.0) * 0.75);

            accum += (barTint * halo * 0.65 + vec3(1.0, 0.98, 0.94) * core * 1.5) * strobeAmp;
        }
    }

    float zNear = evalInterferencePlane(p + vec2(0.012, 0.0), 1.35, t);
    float zMid = evalInterferencePlane(p, 1.85, -t * 0.8);
    float zFar = evalInterferencePlane(p - vec2(0.012, 0.0), 2.35, t * 0.6);
    vec3 dispHaze = vec3(zNear, zMid, zFar) * vec3(0.18, 0.32, 0.48) * (0.25 + highAudio * 0.85);
    float depthFog = exp(-length(p - vec2(0.45, 0.0)) * 2.1);

    vec3 col = accum + dispHaze * depthFog;
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
