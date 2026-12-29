/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Hyperbolic Poincare disk tessellation with bilateral mirror architectural framing, stepped geometric arches, vertical edge-sweep pulses, and center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.08 },
    { "NAME": "uRimFade", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float shapedFft(float v, float pwr) {
    return pow(clamp(v, 0.0, 1.0), pwr) * uAudioGain;
}

vec2 invertCircle(vec2 p, vec2 c, float r2, inout float scaleAcc) {
    vec2 d = p - c;
    float dd = max(dot(d, d), 1e-5);
    if (dd < r2) {
        float k = r2 / dd;
        scaleAcc *= k;
        return c + d * k;
    }
    return p;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = shapedFft(audioBass, 2.5);
    float med = shapedFft(audioMed, 2.2);
    float high = shapedFft(audioHigh, 2.5);

    vec2 mUv = vec2(abs(uv.x), uv.y);
    float archStep = floor(mUv.x * 6.0) / 6.0;
    float archCurve = abs(length(vec2(mUv.x - 0.42, mUv.y + 0.15)) - (0.38 + 0.12 * archStep));
    float archLines = smoothstep(uLineWidth * 1.4, 0.0, archCurve);
    float verticalSweep = pow(0.5 + 0.5 * sin(mUv.y * 8.0 - loopT * 4.0 - med * 3.0 + archStep * 3.14), 4.0);

    vec2 p = mUv * (1.05 / max(uScale, 0.25));
    p = rot2(0.18 * sin(loopT) + 0.25 * med) * p;
    float rDisk = length(p);

    float centerSafe = smoothstep(0.34, 0.43, length(uv));
    float diskMask = smoothstep(1.0, 1.0 - max(uRimFade, 0.02), rDisk);

    float symAngle = 3.14159265 / (5.0 + floor(0.5 + 0.5 * sin(loopT * 0.5) * 2.0));
    vec2 foldN = vec2(-sin(symAngle), cos(symAngle));
    vec2 invCenter = vec2(1.26 + 0.06 * sin(loopT * 2.0) + 0.08 * bass, 0.0);
    float invR2 = 0.74 * 0.74;

    float scaleAcc = 1.0;
    vec2 q = p;
    for (int i = 0; i < 20; i++) {
        q.y = abs(q.y);
        float dFold = dot(q, foldN);
        if (dFold < 0.0) {
            q -= 2.0 * dFold * foldN;
        }
        q = invertCircle(q, invCenter, invR2, scaleAcc);
    }

    float geoDist = abs(length(q - invCenter) - sqrt(invR2)) / max(scaleAcc, 1.0);
    float aa = max(fwidth(geoDist), 0.0012);
    float edgeMask = smoothstep(uLineWidth + aa, max(uLineWidth * 0.15 - aa, 0.0), geoDist);
    float halo = exp(-geoDist / max(uLineWidth * 2.5, 0.008));

    float vertexPulse = exp(-length(q) * 5.0) * (0.4 + 1.2 * high);
    float rimShimmer = smoothstep(0.82, 0.96, rDisk) * diskMask * (0.3 + high);

    vec3 cCyan = vec3(0.10, 0.88, 1.0);
    vec3 cIndigo = vec3(0.42, 0.22, 0.98);
    vec3 cGold = vec3(1.0, 0.78, 0.42);

    vec3 col = mix(cIndigo, cCyan, clamp(rDisk + 0.25 * verticalSweep, 0.0, 1.0));
    col *= (edgeMask * 1.45 + halo * 0.45) * (0.65 + 0.85 * uGlow);
    col += mix(cCyan, cGold, verticalSweep) * archLines * verticalSweep * (0.45 + 0.85 * bass);
    col += cGold * (vertexPulse * 0.4 + rimShimmer * 0.5);

    col *= diskMask * centerSafe;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
