/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments mapped inside a hyperbolic circle-inversion disk with geodesic shimmer",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float chladniField(vec2 p, float n, float m, float aCoef, float bCoef) {
    float pi = 3.14159265;
    return aCoef * sin(n * pi * p.x) * sin(m * pi * p.y)
         + bCoef * sin(m * pi * p.x) * sin(n * pi * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float sub = pow(clamp(max(uAudioSub, audioBass), 0.0, 1.0), 2.5);
    float hi  = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float morphPhase = 0.5 + 0.5 * sin(cyc * gate + 0.5 * sin(cyc) * uSpeed);

    float r2 = max(dot(uv, uv), 1e-5);
    float poincareFactor = 1.0 / max(1.0 - 0.42 * min(r2, 1.8), 0.12);
    vec2 p = uv * uScale * mix(1.0, poincareFactor, 0.48);

    vec2 invCenter = vec2(0.52 * cos(cyc * gate), 0.52 * sin(cyc * gate));
    vec2 dq = p - invCenter;
    float dq2 = max(dot(dq, dq), 1e-5);
    p = mix(p, invCenter + dq / dq2 * 0.36, 0.32);

    float nMode = uModeN + 0.5 * sin(cyc) * uSpeed;
    float mMode = uModeM + 0.5 * cos(cyc) * uSpeed;
    float aCoef = mix(1.0, -0.85, morphPhase) + 0.35 * sub;
    float bCoef = mix(0.85, 1.0, morphPhase);

    float f = chladniField(p, nMode, mMode, aCoef, bCoef);
    float eps = 0.0025;
    float gx = (chladniField(p + vec2(eps, 0.0), nMode, mMode, aCoef, bCoef) - f) / eps;
    float gy = (chladniField(p + vec2(0.0, eps), nMode, mMode, aCoef, bCoef) - f) / eps;
    float gradLen = max(length(vec2(gx, gy)), 0.0001);

    float normDist = abs(f) / gradLen;
    float fw = max(fwidth(normDist), 0.0015);
    float filament = 1.0 - smoothstep(0.0, uLineWidth + fw * 1.5, normDist);
    float glowHalo = exp(-normDist / max(uLineWidth * 1.4, 0.008));

    float perimArc = exp(-abs(sqrt(r2) - 0.72) * 24.0) * (0.45 + 0.55 * sin(atan(uv.y, uv.x) * 6.0 - cyc * gate));

    vec3 teal = vec3(0.08, 0.90, 0.92);
    vec3 violet = vec3(0.62, 0.24, 0.98);
    vec3 gold = vec3(1.0, 0.80, 0.32);

    vec3 resCol = mix(violet, teal, 0.5 + 0.5 * sin(length(p) * 3.0 - cyc * gate));
    resCol = mix(resCol, gold, clamp(sub * 1.2, 0.0, 1.0));

    vec3 col = resCol * (filament * 1.25 + glowHalo * 0.45) * (0.75 + 1.2 * sub);
    col += vec3(0.85, 0.95, 1.0) * pow(clamp(filament, 0.0, 1.0), 2.0) * (0.4 + 1.1 * hi);
    col += vec3(0.35, 0.82, 1.0) * max(perimArc, 0.0) * (0.35 + 0.65 * hi);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
