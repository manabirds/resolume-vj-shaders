/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Parametric Lissajous curves with multi-phase afterglow trails and multi-octave trigonometric domain-warped iso-contour filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreqA", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uFreqB", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float sdSegment(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.0001), 0.0, 1.0);
    return length(pa - ba * h);
}

vec2 trigDomainWarp(vec2 p, float t) {
    vec2 w = p;
    w += 0.022 * vec2(sin(p.y * 4.0 + t), cos(p.x * 4.0 - t));
    w += 0.011 * vec2(cos(w.y * 9.0 - t * 2.0), sin(w.x * 9.0 + t * 2.0));
    w += 0.005 * vec2(sin(w.x * 16.0 + t), cos(w.y * 16.0 - t));
    return w;
}

vec2 lissajousPt(float theta, float fa, float fb, float delta, float scale) {
    return vec2(sin(fa * theta + delta), sin(fb * theta)) * scale;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float midIn = max(audioMed, uAudioMid);
    float mid = (midIn > 0.0001) ? pow(clamp(midIn, 0.0, 1.0), 2.5) : 0.0;

    vec2 wuv = trigDomainWarp(uv, t);
    float scale = 0.42 * (1.0 + 0.06 * sin(t * 2.0));

    float minD0 = 10.0;
    float minD1 = 10.0;
    float minD2 = 10.0;

    float stepT = 6.28318530 / 48.0;
    vec2 prev0 = lissajousPt(0.0, uFreqA, uFreqB, t, scale);
    vec2 prev1 = lissajousPt(0.0, uFreqA, uFreqB, t - 0.16, scale);
    vec2 prev2 = lissajousPt(0.0, uFreqA, uFreqB, t - 0.32, scale);

    for (int i = 0; i < 48; i++) {
        float ang = float(i + 1) * stepT;
        vec2 cur0 = lissajousPt(ang, uFreqA, uFreqB, t, scale);
        vec2 cur1 = lissajousPt(ang, uFreqA, uFreqB, t - 0.16, scale);
        vec2 cur2 = lissajousPt(ang, uFreqA, uFreqB, t - 0.32, scale);

        minD0 = min(minD0, sdSegment(wuv, prev0, cur0));
        minD1 = min(minD1, sdSegment(wuv, prev1, cur1));
        minD2 = min(minD2, sdSegment(wuv, prev2, cur2));

        prev0 = cur0;
        prev1 = cur1;
        prev2 = cur2;
    }

    float g0 = exp(-minD0 / max(uGlow, 0.001));
    float g1 = exp(-minD1 / max(uGlow * 1.4, 0.001)) * 0.55;
    float g2 = exp(-minD2 / max(uGlow * 1.9, 0.001)) * 0.32;

    float isoField = sin(minD0 * 48.0 - t * 2.0);
    float isoLine = 1.0 - smoothstep(0.0, max(fwidth(isoField), 0.001) * 1.6 + 0.04, abs(isoField));
    float isoAura = isoLine * exp(-minD0 * 9.0) * 0.35;

    float pulse = 0.85 + mid * 1.5;
    vec3 col = vec3(0.25, 0.95, 1.15) * g0 * pulse
             + vec3(0.18, 1.05, 0.72) * g1 * pulse
             + vec3(0.55, 0.92, 1.1) * (g2 + isoAura)
             + vec3(0.95, 1.0, 1.05) * pow(clamp(g0, 0.0, 1.0), 3.0) * (0.6 + mid);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
