/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Pseudo-3D double-helix strands with dual-layer Z-parallax optical interference and 3-wavelength RGB chromatic dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

float sdSeg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.0001), 0.0, 1.0);
    return length(pa - ba * h);
}

vec3 evalHelixLayer(vec2 p, float t, float twist, float rungFreq, float glowW, float midPulse) {
    vec3 acc = vec3(0.0);
    vec3 waveOff = vec3(-0.025, 0.0, 0.025);
    float amp = 0.21;

    float phase = p.x * twist + t;
    vec3 y1 = vec3(sin(phase + waveOff.r), sin(phase + waveOff.g), sin(phase + waveOff.b)) * amp;
    vec3 y2 = -y1;

    float depth1 = cos(phase);
    float depth2 = -depth1;
    float w1 = glowW * (1.1 + 0.55 * depth1);
    float w2 = glowW * (1.1 + 0.55 * depth2);

    vec3 d1 = abs(vec3(p.y) - y1);
    vec3 d2 = abs(vec3(p.y) - y2);
    vec3 s1 = exp(-d1 / max(w1, 0.001)) * (0.65 + 0.55 * depth1);
    vec3 s2 = exp(-d2 / max(w2, 0.001)) * (0.65 + 0.55 * depth2);

    float rungMin = 10.0;
    float cell = floor(p.x * rungFreq);
    for (int k = -1; k <= 1; k++) {
        float rx = (cell + float(k) + 0.5) / rungFreq;
        float ry = sin(rx * twist + t) * amp;
        float dR = sdSeg(p, vec2(rx, ry), vec2(rx, -ry));
        rungMin = min(rungMin, dR);
    }

    float rungGlow = exp(-rungMin / max(glowW * 0.85, 0.001)) * (0.5 + midPulse * 1.45);
    vec3 strand1Col = s1 * vec3(0.15, 0.95, 1.15);
    vec3 strand2Col = s2 * vec3(0.12, 1.05, 0.65);
    vec3 bridgeCol = vec3(0.72, 0.92, 1.18) * rungGlow;

    acc = strand1Col + strand2Col + bridgeCol;
    return acc;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float midIn = max(audioMed, uAudioMid);
    float mid = (midIn > 0.0001) ? pow(clamp(midIn, 0.0, 1.0), 2.5) : 0.0;

    float diag = 0.58;
    mat2 rotMain = mat2(cos(diag), -sin(diag), sin(diag), cos(diag));
    vec2 pFront = rotMain * uv;

    float diagBack = -0.32;
    mat2 rotBack = mat2(cos(diagBack), -sin(diagBack), sin(diagBack), cos(diagBack));
    vec2 pBack = (rotBack * (uv * 1.45)) + vec2(0.0, 0.06);

    vec3 frontCol = evalHelixLayer(pFront, t, uTwist, uRungFreq, uGlow, mid);
    vec3 backCol = evalHelixLayer(pBack, -t * 0.5, uTwist * 0.85, uRungFreq * 0.75, uGlow * 1.35, mid * 0.5) * 0.36;

    float edgeFade = smoothstep(1.15, 0.75, abs(uv.x)) * smoothstep(0.68, 0.42, abs(uv.y));
    vec3 col = (frontCol + backCol) * edgeFade;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
