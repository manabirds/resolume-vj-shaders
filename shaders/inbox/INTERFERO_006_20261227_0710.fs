/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mach-Zehnder optical interferometer with hyperbolic circle-inversion geodesic fringes and protected dark center safe zone",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

vec2 circleInvertFold(vec2 p, float rad2) {
    vec2 q = p;
    for (int i = 0; i < 3; i++) {
        q = abs(q);
        if (q.x < q.y) {
            q = q.yx;
        }
        float dd = max(dot(q, q), 0.001);
        if (dd > rad2) {
            q = q * (rad2 / dd);
        }
        q -= vec2(0.18, 0.07);
    }
    return q;
}

float geodesicArc(vec2 p, vec2 center, float radius) {
    return abs(length(p - center) - radius);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float cyc = mod(TIME, 8.0) * 0.78539816339 * uSpeed;

    float bass = (audioBass > 0.0001) ? pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float mid = (audioMed > 0.0001) ? pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain : 0.0;
    float high = (audioHigh > 0.0001) ? pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain : 0.0;

    float rCenter = length(uv);
    float safeGap = max(uCenterGap, 0.35);
    float centerMask = smoothstep(safeGap, safeGap + 0.14, rCenter);

    vec2 folded = circleInvertFold(uv * 1.15, 0.85);
    float beamAngle = cyc * 0.5 + mid * 1.25;
    vec2 beamDir = vec2(cos(beamAngle), sin(beamAngle));
    vec2 sphOrigin = vec2(cos(cyc), sin(cyc)) * 0.24;

    float pathSph = length(folded - sphOrigin);
    float pathPlanar = dot(uv, beamDir) + 0.35 * dot(folded, vec2(-beamDir.y, beamDir.x));
    float opd = pathSph - pathPlanar;
    float phaseShift = cyc * 2.0 + bass * 3.14159265;

    float disp = uDispersion * (0.28 + 0.72 * high);
    vec3 lambdaScale = vec3(1.0 - disp * 0.16, 1.0, 1.0 + disp * 0.18);
    vec3 fringeWave = cos((opd * uFringeDensity * lambdaScale) + phaseShift);
    vec3 fw = max(fwidth(opd * uFringeDensity * lambdaScale), vec3(0.001));
    vec3 crest = smoothstep(-0.15, 0.35 + fw * 0.5, fringeWave);
    vec3 sharpFringe = pow(max(0.5 + 0.5 * fringeWave, vec3(0.0001)), vec3(5.5)) * crest;

    float arc1 = geodesicArc(uv, vec2(0.0), safeGap + 0.12);
    float arc2 = geodesicArc(abs(uv), vec2(0.45, 0.45), 0.38);
    float shimmerWave = 0.5 + 0.5 * sin(atan(uv.y, uv.x) * 16.0 - cyc * 4.0);
    float periShimmer = exp(-arc1 * 48.0) * (0.55 + 0.85 * high) * shimmerWave;
    periShimmer += exp(-arc2 * 56.0) * (0.35 + 0.65 * mid);

    vec3 fringeColor = sharpFringe * vec3(0.18, 0.92, 1.15) * (0.75 + uGlow);
    vec3 secTint = pow(max(sharpFringe.gbr, vec3(0.0001)), vec3(1.6)) * vec3(0.55, 0.25, 1.05);
    vec3 shimmerCol = vec3(0.45, 0.95, 1.0) * periShimmer * (0.6 + uGlow * 0.7);

    vec3 col = (fringeColor + secTint * 0.45 + shimmerCol) * centerMask;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
