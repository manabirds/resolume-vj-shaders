/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kleinian Schottky circle-inversion limit set framing a clean center logo safe zone with bilateral mirror stepped arches [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uArchSplit", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float curveFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

vec2 invCircle(vec2 q, vec2 center, float r2, float curScale, out float nextScale) {
    vec2 d = q - center;
    float dd = max(dot(d, d), 1e-5);
    float k = r2 / dd;
    nextScale = curScale * k;
    return center + d * k;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = curveFft(audioBass) * uAudioGain;
    float med  = curveFft(audioMed) * uAudioGain;
    float high = curveFft(audioHigh) * uAudioGain;

    float safeGap = max(uCenterGap, 0.35);
    float rCenter = length(uv);
    float safeMask = smoothstep(safeGap * 0.94, safeGap * 1.06, rCenter);

    vec2 muv = vec2(abs(uv.x), uv.y);
    float archDist = length(muv - vec2(0.0, -0.15));
    float archStep = floor(archDist * 5.0) / 5.0;
    float archRib = 1.0 - smoothstep(0.0, max(fwidth(archDist * 5.0), 0.005) * 0.25, abs(fract(archDist * 5.0) - 0.5));
    float edgeSweep = exp(-abs(muv.y - sin(loopPhase) * 0.45) * 8.0) * smoothstep(safeGap, safeGap + 0.4, muv.x);

    float twist = 0.22 * sin(loopPhase) + 0.35 * med;
    mat2 rotM = mat2(cos(twist), -sin(twist), sin(twist), cos(twist));
    vec2 q = rotM * (muv * uScale);
    q.x += 0.04 * uArchSplit * archStep;

    float breath = 1.0 + 0.12 * bass * cos(loopPhase);
    vec2 c1 = vec2(1.05 * breath, 0.0);
    vec2 c2 = vec2(0.0, 0.98 * breath);
    vec2 c3 = vec2(0.72, -0.72);
    float r1 = 0.62;
    float r2 = 0.56;
    float r3 = 0.46;

    const int MAX_INV = 18;
    float scaleAcc = 1.0;
    float hits = 0.0;
    float arcAccum = 0.0;
    float fwBase = max(fwidth(rCenter), 0.0015);

    for (int i = 0; i < MAX_INV; i++) {
        q = abs(q);
        float d1 = length(q - c1);
        float d2 = length(q - c2);
        float d3 = length(q - c3);
        float nScale = scaleAcc;

        if (d1 < r1) {
            q = invCircle(q, c1, r1 * r1, scaleAcc, nScale);
            hits += 1.0;
        } else if (d2 < r2) {
            q = invCircle(q, c2, r2 * r2, scaleAcc, nScale);
            hits += 1.0;
        } else if (d3 < r3) {
            q = invCircle(q, c3, r3 * r3, scaleAcc, nScale);
            hits += 1.0;
        }
        scaleAcc = min(nScale, 80.0);

        float arcD = min(abs(d1 - r1), min(abs(d2 - r2), abs(d3 - r3))) / max(scaleAcc, 1.0);
        float line = 1.0 - smoothstep(uLineWidth * 0.4, uLineWidth * 0.4 + fwBase * 1.8, arcD);
        arcAccum += line * (1.0 / (1.0 + float(i) * 0.14));
    }

    float limitSet = exp(-abs(length(q) - 0.85) / max(scaleAcc, 1.0) * 28.0);
    float pearlShimmer = pow(clamp(hits / float(MAX_INV), 0.0, 1.0), 2.0) * (0.4 + 1.3 * high);

    vec3 arcCol = mix(vec3(0.08, 0.72, 1.0), vec3(0.72, 0.35, 1.0), clamp(hits / 12.0, 0.0, 1.0));
    vec3 pearlCol = vec3(0.95, 0.98, 1.0) * (pearlShimmer + limitSet * 0.55);
    vec3 frameCol = vec3(0.25, 0.88, 0.95) * (archRib * 0.35 * uArchSplit + edgeSweep * 0.7);

    vec3 col = (arcCol * arcAccum * uGlow + pearlCol + frameCol) * safeMask;
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
