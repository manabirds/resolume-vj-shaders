/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous parametric curves with 3-phase afterglow trails, polar logarithmic spiral symmetry, counter-rotating radial interference, and beat ripples.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
        { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
        { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
        { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
        { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
    ]
}*/
const int SEGMENTS = 48;

float sdSegLissajous(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec2 evalLissajousPt(float t, float freqA, float freqB, float delta) {
    return vec2(sin(freqA * t + delta), sin(freqB * t)) * 0.42;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopPhase = TIME * 0.78539816;
    float midAudio = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));

    float rDist = length(uv);
    float ang = atan(uv.y, uv.x);
    float logR = log(max(rDist, 1e-4));

    float spiralCW = sin(logR * 7.0 - ang * 4.0 + loopPhase * 2.0);
    float spiralCCW = cos(logR * 7.0 + ang * 4.0 - loopPhase * 2.0);
    float radialRipple = sin(rDist * 22.0 - TIME * uSpeed * 3.0 + midAudio * 4.0);
    float interference = pow(clamp(0.5 + 0.25 * (spiralCW * spiralCCW + radialRipple), 0.0, 1.0), 3.0) * smoothstep(0.95, 0.15, rDist);

    vec3 col = vec3(0.0);
    float freqA = floor(uFreqA + 0.5);
    float freqB = floor(uFreqB + 0.5);

    for (int tr = 0; tr < 3; tr++) {
        float ftr = float(tr);
        float delta = TIME * uSpeed - ftr * 0.18 + sin(loopPhase) * 0.15;
        float minD = 1e4;
        vec2 prevPt = evalLissajousPt(0.0, freqA, freqB, delta);

        for (int i = 0; i < SEGMENTS; i++) {
            float tNext = (float(i + 1) / float(SEGMENTS)) * 6.2831853;
            vec2 nextPt = evalLissajousPt(tNext, freqA, freqB, delta);
            minD = min(minD, sdSegLissajous(uv, prevPt, nextPt));
            prevPt = nextPt;
        }

        float trailFade = 1.0 / (1.0 + ftr * 0.9);
        float core = exp(-minD / max(uGlow, 0.001));
        float halo = exp(-minD / max(uGlow * 4.5, 0.006)) * 0.38;

        vec3 cyan = vec3(0.06, 0.92, 1.0);
        vec3 mint = vec3(0.18, 1.0, 0.68);
        vec3 pureWhite = vec3(0.96, 1.0, 1.0);

        vec3 curveTint = mix(cyan, mint, ftr * 0.45);
        col += (curveTint * (core + halo) + pureWhite * core * 0.7) * trailFade * (1.0 + midAudio * 1.65);
    }

    col += mix(vec3(0.05, 0.65, 0.9), vec3(0.18, 0.95, 0.72), 0.5 + 0.5 * radialRipple) * interference * (0.28 + midAudio * 0.85);
    col *= smoothstep(1.15, 0.45, rDist);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
