/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Art Deco Bilateral Architectural Stepped Arches and Sunburst Line Art with Center Safe Zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0, "LABEL": "Pulse Speed" },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0, "LABEL": "Frame Scale" },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5, "LABEL": "Glow Intensity" },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.75, "LABEL": "Center Safe Gap" },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0, "LABEL": "Arch Steps" },
    { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 36.0, "LABEL": "Sunburst Rays" },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio Low" },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio Mid" },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0, "LABEL": "Audio High" },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true, "LABEL": "Layer3 Alpha" }
  ]
}*/
float shapedFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

float sdSteppedBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopT = mod(TIME, 8.0) * 0.78539816339;
    float low = shapedFft(max(uAudioLow, audioBass));
    float mid = shapedFft(max(uAudioMid, audioMed));
    float high = shapedFft(max(uAudioHigh, audioHigh));

    float gap = max(uCenterGap, 0.35);
    vec2 p = vec2(abs(uv.x), uv.y) * uScale;
    float safeRect = sdSteppedBox(vec2(abs(uv.x), abs(uv.y)), vec2(gap, gap * 0.62));
    float safeMask = smoothstep(0.0, 0.045, safeRect);
    if (safeMask <= 0.001) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, uAlphaMode ? 0.0 : 1.0);
        return;
    }

    const int MAX_STEPS = 10;
    float archMask = 0.0;
    float archAura = 0.0;
    float stepsActive = clamp(uStepCount, 2.0, 10.0);

    for (int i = 0; i < MAX_STEPS; i++) {
        float fi = float(i);
        float active = 1.0 - step(stepsActive, fi);
        float w = gap + 0.055 + fi * 0.058;
        float h = gap * 0.64 + (stepsActive - fi) * 0.048;

        float boxD = abs(sdSteppedBox(vec2(p.x, abs(p.y)), vec2(w, h)));
        float doubleLine = min(boxD, abs(boxD - 0.008));
        float aa = max(fwidth(doubleLine), 1e-4);

        archMask += active * (1.0 - smoothstep(0.001, 0.004 + aa * 1.4, doubleLine));
        archAura += active * exp(-doubleLine * 75.0) * (0.45 + 0.55 * low);
    }

    float pillarD = abs(fract((p.x - gap) * 14.0) - 0.5) / 14.0;
    float chevronD = abs(fract((p.x * 1.2 + abs(p.y) * 0.75) * 7.0) - 0.5) / 7.0;
    float pillarZone = smoothstep(gap + 0.02, gap + 0.08, p.x) * (1.0 - smoothstep(0.76, 0.92, p.x));
    float pillarLine = (1.0 - smoothstep(0.001, 0.005 + max(fwidth(pillarD), 1e-4), pillarD)) * pillarZone;
    float chevronLine = (1.0 - smoothstep(0.001, 0.006 + max(fwidth(chevronD), 1e-4), chevronD)) * pillarZone;

    vec2 cornerP = vec2(p.x - (gap + 0.35), abs(p.y) - (gap * 0.65));
    float cornerAng = atan(cornerP.y, cornerP.x + 1e-6);
    float rayWave = abs(sin(cornerAng * floor(uRayCount + 0.5) + 0.3 * sin(loopT)));
    float rayLine = (1.0 - smoothstep(0.015, 0.06 + max(fwidth(rayWave), 1e-4), rayWave)) * smoothstep(0.15, 0.45, length(cornerP));

    float sweepPos = sin(p.y * 5.0 - loopT * floor(uSpeed * 2.0 + 0.5) * 2.0);
    float edgeSweep = pow(max(sweepPos, 0.0), 3.0) * (0.45 + 1.25 * low);

    vec3 colPlatinum = vec3(0.92, 0.96, 1.00);
    vec3 colCyan = vec3(0.16, 0.86, 0.98);
    vec3 colChampagne = vec3(0.96, 0.86, 0.64);

    vec3 col = colPlatinum * archMask + colCyan * (archAura * uGlow + pillarLine * (0.65 + edgeSweep));
    col += colChampagne * (chevronLine * (0.45 + 0.75 * mid) + rayLine * (0.35 + 0.85 * high));
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
