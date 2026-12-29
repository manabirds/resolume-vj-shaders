/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred-geometry star polygon chord lattice with dual-layer Z-parallax optical interference, RGB chromatic dispersion, soft depth fog, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 12.0, "MIN": 8.0, "MAX": 16.0 },
    { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float sdSeg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

vec2 starPolygonField(vec2 p, float nVerts, float stepK, float ringR) {
    float theta = atan(p.y, p.x);
    float sector = 6.2831853 / nVerts;
    float folded = mod(theta + sector * 0.5, sector) - sector * 0.5;
    vec2 fp = length(p) * vec2(cos(folded), abs(sin(folded)));

    float minChord = 1e4;
    float overlapCount = 0.0;

    const int MAX_V = 16;
    for (int i = 0; i < MAX_V; i++) {
        if (float(i) >= nVerts) break;
        float a1 = sector * float(i);
        float a2 = sector * (float(i) + stepK);
        vec2 v1 = ringR * vec2(cos(a1), sin(a1));
        vec2 v2 = ringR * vec2(cos(a2), sin(a2));
        float d = sdSeg(p, v1, v2);
        minChord = min(minChord, d);
        overlapCount += exp(-d * 90.0);
    }

    float outerRing = abs(length(fp) - ringR);
    return vec2(min(minChord, outerRing), overlapCount);
}

vec3 sampleParallaxPlane(vec2 uv, float zDepth, float nVerts, float stepK, float ringR, float disp) {
    vec2 p = uv * zDepth;
    vec2 off = normalize(vec2(0.8, 0.6)) * disp;
    vec2 fR = starPolygonField(p + off, nVerts, stepK, ringR);
    vec2 fG = starPolygonField(p, nVerts, stepK, ringR);
    vec2 fB = starPolygonField(p - off, nVerts, stepK, ringR);

    float aa = max(fwidth(fG.x), 0.0012);
    vec3 lines = vec3(
        smoothstep(0.008 + aa, 0.001, fR.x),
        smoothstep(0.008 + aa, 0.001, fG.x),
        smoothstep(0.008 + aa, 0.001, fB.x)
    );
    vec3 halo = exp(-vec3(fR.x, fG.x, fB.x) * 55.0) * 0.45;
    float nodes = smoothstep(0.8, 2.2, fG.y);
    return (lines + halo) + vec3(0.88, 0.96, 1.0) * nodes * 0.55;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bassReact = pow(clamp(audioBass, 0.0, 1.0), 2.5) + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.3;
    float midReact = pow(clamp(audioMed, 0.0, 1.0), 2.2) + pow(clamp(uAudioMid, 0.0, 1.0), 2.0) * 0.25;
    float highReact = pow(clamp(audioHigh, 0.0, 1.0), 2.5) + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.3;

    float safeRadius = max(uCenterGap, 0.35);
    float r = length(uv);
    float centerMask = smoothstep(safeRadius - 0.03, safeRadius + 0.06, r);

    float nVerts = clamp(floor(uVertices + 0.5), 8.0, 16.0);
    float stepK = clamp(floor(uChordStep + 0.5), 2.0, nVerts * 0.5 - 0.5);
    float ringR = (0.76 + 0.08 * bassReact) / max(uScale, 0.3);

    vec2 pNear = rot2(loopT * 0.5 + 0.35 * midReact) * uv;
    vec2 pFar = rot2(-loopT * 0.35 + 0.25) * (uv + vec2(0.03 * sin(loopT), 0.03 * cos(loopT)));

    float disp = 0.006 + 0.012 * highReact;
    vec3 planeNear = sampleParallaxPlane(pNear, 1.0, nVerts, stepK, ringR, disp);
    vec3 planeFar = sampleParallaxPlane(pFar, 1.28, nVerts, max(stepK - 1.0, 2.0), ringR * 0.92, disp * 1.4);

    float fogNear = exp(-0.45 * max(r - safeRadius, 0.0));
    float fogFar = exp(-1.25 * max(r - safeRadius, 0.0));

    vec3 cIce = vec3(0.92, 0.98, 1.0);
    vec3 cCyan = vec3(0.08, 0.88, 1.0);
    vec3 cAqua = vec3(0.18, 0.96, 0.78);
    vec3 cVioletGold = mix(vec3(0.55, 0.28, 0.98), vec3(0.96, 0.76, 0.42), 0.5 + 0.5 * sin(r * 8.0 - loopT));

    vec3 radialTint = mix(cIce, cCyan, smoothstep(safeRadius, 0.62, r));
    radialTint = mix(radialTint, mix(cAqua, cVioletGold, smoothstep(0.68, 0.98, r)), smoothstep(0.55, 0.95, r));

    vec3 col = (planeNear * fogNear * 1.15 + planeFar * fogFar * 0.55) * radialTint;
    col *= (0.65 + 0.85 * uGlow) * (0.85 + 0.8 * bassReact) * centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
