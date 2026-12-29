/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vertical stack of motorized kinetic LED halo rings with DMX pixel-segmented chase and bilateral stepped architectural framing.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uTiltAmp", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "uSegCount", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "uChaseSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float dmxPixelCell(float normPos, float segCount, float seed, float chaseTime) {
    float cellId = floor(normPos * segCount);
    float cellF = 0.5 - abs(fract(normPos * segCount) - 0.5);
    float h = fract(sin(cellId * 91.7 + seed * 47.3) * 43758.5453123);
    float gap = smoothstep(0.06, 0.14, cellF);
    float pulse = pow(fract(h + chaseTime), 2.4);
    return gap * (0.28 + 0.95 * pulse);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float t8 = TIME * (6.28318530718 / 8.0);
    vec3 col = vec3(0.0);

    const int NUM_RINGS = 7;
    for (int i = 0; i < NUM_RINGS; i++) {
        float fi = float(i) / 6.0 - 0.5;
        float yOff = fi * 0.62 + 0.04 * sin(t8 + float(i) * 0.85);
        float tilt = uTiltAmp * (0.35 + 0.65 * sin(TIME * uSpeed * 0.85 + float(i) * 0.68 + t8)) + mid * 0.22;

        float rx = (0.34 - 0.06 * abs(fi)) * uScale;
        float ry = max(rx * abs(cos(tilt * 1.35)) + 0.025, 0.022);
        vec2 p = vec2(uv.x, uv.y - yOff);
        vec2 ep = p / vec2(rx, ry);

        float fEll = length(ep) - 1.0;
        float fw = max(fwidth(fEll), 1e-4);
        float core = 1.0 - smoothstep(0.0, 1.75 * fw, abs(fEll));
        float halo = exp(-abs(fEll) * 14.0) * 0.38;

        float ringAng = atan(ep.y, ep.x + 1e-6);
        float depthAtten = clamp(0.62 + 0.38 * sin(ringAng), 0.24, 1.0);
        float dir = (mod(float(i), 2.0) < 0.5) ? 1.0 : -1.0;
        float segNorm = fract(ringAng / 6.28318530718 + TIME * uChaseSpeed * 0.14 * dir);

        float dmx = dmxPixelCell(segNorm, uSegCount, float(i), TIME * uChaseSpeed * 0.55 + float(i) * 0.14);
        float kick = 1.0 + bass * 1.65;

        vec3 ringCol = mix(vec3(0.14, 0.36, 0.96), vec3(0.20, 0.92, 1.0), depthAtten);
        ringCol = mix(ringCol, vec3(0.92, 0.96, 1.0), clamp(dmx * 0.55 + high * 0.5, 0.0, 1.0));
        col += ringCol * (core * dmx + halo * 0.65) * depthAtten * kick * uGlow;
    }

    float ax = abs(uv.x);
    float ay = abs(uv.y);
    float stepX = floor(ax * 6.0) / 6.0;
    float archY = 0.44 - stepX * 0.38;
    float dArch = min(abs(ay - archY), abs(ax - (0.56 + 0.07 * floor(ay * 5.0))));
    float fwA = max(fwidth(dArch), 1e-4);
    float archEdge = (1.0 - smoothstep(0.0, 1.8 * fwA, dArch)) * smoothstep(0.42, 0.54, ax);
    float vSweep = pow(0.5 + 0.5 * sin(uv.y * 5.5 - TIME * uSpeed * 2.2 + t8), 5.0);
    col += vec3(0.22, 0.72, 1.0) * archEdge * (0.28 + 0.9 * vSweep + bass * 0.8) * uGlow;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
