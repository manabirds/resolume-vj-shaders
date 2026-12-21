/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous Lissajous Parametric Curves with Afterglow Trails",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float segDist(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

vec2 lissajousPos(float t, float delta, float a, float b) {
    return vec2(sin(a * t + delta), sin(b * t)) * 0.42;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float midBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + audioMed * 0.5;

    vec3 col = vec3(0.0);
    float minD1 = 100.0;
    float minD2 = 100.0;
    float minD3 = 100.0;

    const int STEPS = 48;
    float dt = TWO_PI / float(STEPS);

    vec2 p1Prev = lissajousPos(0.0, loopT, uFreqA, uFreqB);
    vec2 p2Prev = lissajousPos(0.0, loopT + 0.25, uFreqA, uFreqB);
    vec2 p3Prev = lissajousPos(0.0, loopT + 0.5, uFreqA, uFreqB);

    for (int i = 1; i <= STEPS; i++) {
        float t = float(i) * dt;
        vec2 p1 = lissajousPos(t, loopT, uFreqA, uFreqB);
        vec2 p2 = lissajousPos(t, loopT + 0.25, uFreqA, uFreqB);
        vec2 p3 = lissajousPos(t, loopT + 0.5, uFreqA, uFreqB);
        minD1 = min(minD1, segDist(uv, p1Prev, p1));
        minD2 = min(minD2, segDist(uv, p2Prev, p2));
        minD3 = min(minD3, segDist(uv, p3Prev, p3));
        p1Prev = p1;
        p2Prev = p2;
        p3Prev = p3;
    }

    float g = uGlow * (1.0 + midBoost * 1.5);
    col += vec3(0.0, 0.8, 1.0) * (g / (minD1 + 0.002)) * 0.85;
    col += vec3(0.1, 1.0, 0.5) * (g / (minD2 + 0.003)) * 0.55;
    col += vec3(1.0, 0.3, 0.8) * (g / (minD3 + 0.004)) * 0.45;
    col += vec3(1.0) * smoothstep(0.006, 0.0, minD1) * 1.2;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
