/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kleinian Schottky circle-inversion limit set with triangular lattice folding, cell-hash sparsity, diagonal phase wave, and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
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
    p = fract(p * vec2(231.19, 389.47));
    p += dot(p, p + 31.73);
    return fract(p.x * p.y);
}

vec3 triLatticeFold(vec2 p) {
    vec2 n1 = vec2(0.8660254, -0.5);
    vec2 n2 = vec2(0.0, 1.0);
    p.x = abs(p.x);
    p -= 2.0 * min(0.0, dot(p, n1)) * n1;
    p.x = abs(p.x);
    p -= 2.0 * min(0.0, dot(p, n1)) * n1;
    vec2 cell = floor(p * 3.0 + 0.5);
    float sparse = smoothstep(0.25, 0.82, hash21(cell));
    float seam = abs(dot(fract(p * 3.0) - 0.5, n2));
    return vec3(p, sparse * smoothstep(0.18, 0.0, seam));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float safeRadius = max(uCenterGap, 0.35);
    float distCenter = length(uv);
    float centerMask = smoothstep(safeRadius - 0.03, safeRadius + 0.06, distCenter);

    vec2 p = rot2(loopT * 0.5 + med * 0.45) * (uv * uScale);
    vec3 tri = triLatticeFold(p * 0.85);
    p = mix(p, tri.xy, 0.35);

    float diagWave = 0.5 + 0.5 * sin(dot(uv, normalize(vec2(0.76, 0.65))) * 7.0 - loopT * 3.0);
    float wavePulse = pow(diagWave, 2.0);

    float invRad = 0.86 + 0.10 * sin(loopT * 2.0) + 0.12 * bass;
    float r2 = invRad * invRad;
    vec2 cCenter = vec2(invRad, 0.0);

    vec2 q = p;
    float scaleAcc = 1.0;
    float minOrb = 1e4;

    const int MAX_INV = 18;
    for (int i = 0; i < MAX_INV; i++) {
        q = abs(q);
        if (q.x < q.y) {
            q = q.yx;
        }
        q.x -= 0.55;
        vec2 d = q - cCenter;
        float dd = max(dot(d, d), 1e-5);
        if (dd < r2) {
            float k = r2 / dd;
            q = cCenter + d * k;
            scaleAcc *= k;
        }
        q = rot2(0.12 * sin(loopT + float(i) * 0.25)) * q;
        minOrb = min(minOrb, abs(length(q) - 0.52));
    }

    float arcDist = minOrb / max(scaleAcc, 1.0);
    float aa = max(fwidth(arcDist), 0.0012);
    float lineMask = smoothstep(uLineWidth + aa, max(uLineWidth * 0.2 - aa, 0.0), arcDist);
    float halo = exp(-arcDist / max(uLineWidth * 2.6, 0.008)) * (0.45 + 0.55 * wavePulse);

    float pearlNode = exp(-length(q) * 4.5) * (0.3 + 1.1 * high);
    float latticeAccent = tri.z * (0.3 + 0.7 * wavePulse);

    vec3 colA = vec3(0.05, 0.72, 1.0);
    vec3 colB = vec3(0.55, 0.18, 0.96);
    vec3 colC = vec3(1.0, 0.88, 0.62);

    vec3 col = mix(colB, colA, clamp(wavePulse + 0.25 * lineMask, 0.0, 1.0));
    col *= (lineMask * 1.35 + halo * 0.65) * (0.7 + 0.8 * uGlow);
    col += colC * (pearlNode * 0.5 + latticeAccent * 0.35) * (0.5 + bass);
    col *= centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
