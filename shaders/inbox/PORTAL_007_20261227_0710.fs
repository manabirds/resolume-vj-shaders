/*{
    "ISFVSN": "2.0",
    "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Infinite-mirror polygonal neon portal with kaleidoscopic N-fold angular sector folding surrounding a clean dark center logo safe zone.",
    "INPUTS": [
        { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
        { "NAME": "uSides", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 },
        { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.5, "MAX": 1.5 },
        { "NAME": "uFrameWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
        { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.65 },
        { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
        { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
    ]
}*/
vec2 rotPortal(vec2 p, float a) {
    float c = cos(a);
    float s = sin(a);
    return vec2(c * p.x - s * p.y, s * p.x + c * p.y);
}

vec2 foldSector(vec2 p, float nSides) {
    float sector = 6.2831853 / max(nSides, 3.0);
    float ang = atan(p.y, p.x);
    float folded = abs(mod(ang + sector * 0.5, sector) - sector * 0.5);
    return vec2(cos(folded), sin(folded)) * length(p);
}

float sdPolygonRing(vec2 p, float nSides, float radius) {
    vec2 fp = foldSector(p, nSides);
    float halfSector = 3.14159265 / max(nSides, 3.0);
    float apothem = radius * cos(halfSector);
    return abs(fp.x - apothem);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopPhase = TIME * 0.78539816;
    float bass = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));

    float safeGap = max(uCenterGap, 0.35);
    float rDist = length(uv);
    float safeMask = smoothstep(safeGap - 0.03, safeGap + 0.06, rDist);

    vec3 col = vec3(0.0);
    float depthSpan = 2.6;
    float sides = floor(uSides + 0.5);

    for (int i = 0; i < 12; i++) {
        float fi = float(i);
        float zNorm = fract(fi / 12.0 - TIME * uSpeed * 0.25);
        float scale = exp(-zNorm * depthSpan) * (1.28 + bass * 0.28);
        float twistAng = zNorm * uTwist * 2.4 + sin(loopPhase) * 0.12;

        vec2 q = rotPortal(uv, twistAng);
        float ringD = sdPolygonRing(q, sides, scale);
        float fade = smoothstep(0.02, 0.18, zNorm) * smoothstep(1.0, 0.35, zNorm);

        float fw = max(fwidth(ringD), 1e-4);
        float tube = 1.0 - smoothstep(uFrameWidth * 0.45, uFrameWidth + fw * 1.4, ringD);
        float glow = exp(-ringD / max(uFrameWidth * 2.4, 0.008)) * 0.42;

        vec3 cyan = vec3(0.10, 0.90, 1.0);
        vec3 violet = vec3(0.62, 0.25, 1.0);
        vec3 whiteNeon = vec3(0.96, 0.98, 1.0);

        vec3 frameTint = mix(cyan, violet, fract(fi * 0.33 + zNorm));
        col += (frameTint * (tube + glow) + whiteNeon * tube * 0.55) * fade * (1.0 + bass * 1.25);
    }

    col *= safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }
    gl_FragColor = vec4(col, alpha);
}
