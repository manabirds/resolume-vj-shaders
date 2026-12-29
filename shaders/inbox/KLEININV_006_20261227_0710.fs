/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Kleinian Schottky circle-inversion limit set framing a clean center logo safe zone with geodesic arcs and pearl shimmer",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float twist = cyc * gate * 0.5 + 0.5 * sin(cyc) * uSpeed + med * 1.2;

    float cs = cos(twist);
    float sn = sin(twist);
    vec2 q = mat2(cs, -sn, sn, cs) * (uv * uScale);

    float safeGap = max(uCenterGap, 0.35);
    float radialR = length(uv);
    float centerMask = smoothstep(safeGap, safeGap + 0.08, radialR);

    float breath = 1.0 + 0.08 * sin(cyc) * uSpeed + 0.14 * bass;
    float boxW = 0.86 * breath;
    float invRadius2 = 1.04 * breath;

    const int MAX_INV = 18;
    float scaleAcc = 1.0;
    float minArc = 100.0;
    float invHits = 0.0;

    for (int i = 0; i < MAX_INV; i++) {
        q = abs(q);
        if (q.x < q.y) {
            q = q.yx;
        }
        q.x -= boxW;
        float d2 = max(dot(q, q), 1e-5);
        if (d2 < invRadius2) {
            float k = invRadius2 / d2;
            q *= k;
            scaleAcc *= k;
            invHits += 1.0;
        }
        q.x += boxW * 0.5;
        float arcDist = abs(length(q) - 0.72) / max(scaleAcc, 1.0);
        minArc = min(minArc, arcDist);
    }

    float fw = max(fwidth(minArc), 0.0012);
    float geodesic = 1.0 - smoothstep(0.0, uLineWidth + fw * 1.5, minArc);
    float halo = exp(-minArc / max(uLineWidth * 1.8, 0.008)) * 0.55;

    float pearlShimmer = pow(clamp(invHits / float(MAX_INV), 0.0, 1.0), 2.2) * (0.5 + 1.4 * high);
    float perimGlow = exp(-abs(radialR - (safeGap + 0.04)) * 28.0) * (0.35 + 0.65 * sin(atan(uv.y, uv.x) * 10.0 + cyc * gate));

    vec3 aqua = vec3(0.08, 0.88, 0.96);
    vec3 royal = vec3(0.32, 0.25, 0.98);
    vec3 pearl = vec3(0.95, 0.92, 1.0);

    vec3 arcCol = mix(royal, aqua, clamp(invHits * 0.09, 0.0, 1.0));
    arcCol = mix(arcCol, pearl, clamp(pearlShimmer, 0.0, 1.0));

    vec3 col = arcCol * (geodesic * 1.25 + halo) * uGlow * (0.85 + 0.9 * bass);
    col += vec3(0.45, 0.85, 1.0) * max(perimGlow, 0.0) * (0.4 + 0.6 * high);
    col *= centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
