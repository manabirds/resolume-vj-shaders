/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-axis ILDA galvanometer laser scan wings with mirrored SDF segments, white-core vertex dwell hotspots, hexagonal lattice sparsity, diagonal phase wave, and center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    p = fract(p * vec2(191.37, 419.23));
    p += dot(p, p + 37.91);
    return fract(p.x * p.y);
}

float shapedFft(float v, float pwr) {
    return pow(clamp(v, 0.0, 1.0), pwr) * uAudioGain;
}

vec2 sdSegmentDwell(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a;
    vec2 ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    float dSeg = length(pa - ba * h);
    float dVert = min(length(p - a), length(p - b));
    return vec2(dSeg, dVert);
}

vec2 hexGratingFold(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = p - gv;
    float hexEdge = max(abs(gv.x), dot(abs(gv), normalize(r)));
    return vec2(smoothstep(0.3, 0.85, hash21(id)), smoothstep(0.12, 0.0, abs(0.45 - hexEdge)));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = shapedFft(audioBass, 2.5);
    float med = shapedFft(audioMed, 2.2);
    float high = shapedFft(audioHigh, 2.5);

    float centerSafe = smoothstep(0.34, 0.43, length(uv));
    vec2 p = vec2(abs(uv.x), uv.y);

    float dihedral = 0.24 * sin(loopT * 2.0) + 0.35 * med;
    float diagWave = 0.5 + 0.5 * sin(dot(uv, normalize(vec2(0.8, 0.6))) * 7.5 - loopT * 3.0);
    float waveMask = pow(diagWave, 2.0);
    vec2 hexData = hexGratingFold(p * 6.0);

    vec3 accum = vec3(0.0);
    const int BEAMS = 12;
    for (int i = 0; i < BEAMS; i++) {
        float fi = float(i);
        float fracI = fi / float(BEAMS - 1);
        float angA = -0.55 + fracI * 1.45 * uSpread + dihedral;
        float angB = angA + 0.26 * sin(loopT + fi * 0.55);

        vec2 v0 = vec2(0.36 + 0.06 * fracI, -0.18 + 0.24 * fracI);
        vec2 v1 = v0 + rot2(angA) * vec2(0.42 + 0.14 * sin(loopT * 2.0 + fi), 0.12 * cos(fi));
        vec2 v2 = v1 + rot2(angB) * vec2(0.24 * uSpread, 0.18 * (fracI - 0.4));

        vec2 d1 = sdSegmentDwell(p, v0, v1);
        vec2 d2 = sdSegmentDwell(p, v1, v2);
        float segDist = min(d1.x, d2.x);
        float vertDist = min(d1.y, d2.y);

        float aa = max(fwidth(segDist), 0.001);
        float beamCore = smoothstep(0.0055 + aa, 0.0005, segDist);
        float beamGlow = exp(-segDist * 70.0) * 0.55;
        float dwellSpot = exp(-vertDist * 95.0) * uDwell * (0.75 + 0.9 * bass);

        float altColor = smoothstep(-0.3, 0.3, sin(fi * 1.3 + loopT * 2.0 + high * 3.0));
        vec3 laserTint = mix(vec3(0.05, 0.92, 1.0), vec3(0.98, 0.18, 0.82), altColor);

        accum += laserTint * (beamCore * 1.35 + beamGlow) * (0.7 + 0.8 * bass);
        accum += vec3(1.0, 0.98, 0.95) * dwellSpot * 1.35;
    }

    accum += vec3(0.15, 0.88, 1.0) * hexData.x * hexData.y * waveMask * 0.38;
    vec3 col = accum * (0.65 + 0.85 * uGlow) * centerSafe;

    col = acesApprox(col) * 1.9;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
