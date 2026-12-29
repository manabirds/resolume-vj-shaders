/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Continuous Hilbert space-filling fractal curve with hyperbolic circle-inversion folding, geodesic curved arcs, traveling energy pulses, and perimeter shimmer.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 4.0, "MIN": 3.0, "MAX": 5.0 },
    { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.12 },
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

vec2 hyperbolicFold(vec2 uv, float loopT, float med, out float arcDist, out float rimMask) {
    vec2 q = rot2(0.12 * sin(loopT) + 0.18 * med) * uv;
    vec2 c = vec2(1.22, 0.0);
    float r2 = 0.68 * 0.68;
    float sc = 1.0;
    vec2 f = q;
    for (int i = 0; i < 6; i++) {
        f = abs(f);
        vec2 d = f - c;
        float dd = max(dot(d, d), 1e-5);
        if (dd < r2) {
            float k = r2 / dd;
            f = c + d * k;
            sc *= k;
        }
    }
    arcDist = abs(length(f - c) - 0.68) / max(sc, 1.0);
    float rDisk = length(q);
    rimMask = smoothstep(0.95, 0.58, rDisk);
    float mobius = 1.0 / max(1.0 - 0.18 * dot(q, q), 0.45);
    return q * mobius;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bassReact = pow(clamp(audioBass, 0.0, 1.0), 2.5) + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.35;
    float midReact = pow(clamp(audioMed, 0.0, 1.0), 2.2) + pow(clamp(uAudioMid, 0.0, 1.0), 2.0) * 0.25;
    float highReact = pow(clamp(audioHigh, 0.0, 1.0), 2.5) + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 0.35;

    float geoArcDist = 0.0;
    float rimMask = 1.0;
    vec2 warped = hyperbolicFold(uv, loopT, midReact, geoArcDist, rimMask);

    vec2 p = warped / max(uScale, 0.25) + 0.5;
    float boxMask = step(0.0, p.x) * step(p.x, 1.0) * step(0.0, p.y) * step(p.y, 1.0);
    p = clamp(p, 0.0, 1.0);

    int order = int(clamp(floor(uOrder + 0.5), 3.0, 5.0));
    vec2 eIn = vec2(0.0);
    vec2 eOut = vec2(0.0);
    float pathIdx = 0.0;
    float scalePow = 1.0;

    const int MAX_ORDER = 5;
    for (int i = 0; i < MAX_ORDER; i++) {
        if (i >= order) break;
        vec2 q = step(0.5, p);
        p = p * 2.0 - q;
        scalePow *= 2.0;

        float sub = 0.0;
        if (q.x < 0.5 && q.y < 0.5) {
            sub = 0.0;
            eOut = vec2(0.0, 1.0);
            p = p.yx;
            eIn = eIn.yx;
            eOut = eOut.yx;
        } else if (q.x < 0.5 && q.y >= 0.5) {
            sub = 1.0;
            eIn = vec2(0.0, -1.0);
            eOut = vec2(1.0, 0.0);
        } else if (q.x >= 0.5 && q.y >= 0.5) {
            sub = 2.0;
            eIn = vec2(-1.0, 0.0);
            eOut = vec2(0.0, -1.0);
        } else {
            sub = 3.0;
            eIn = vec2(0.0, 1.0);
            p = vec2(1.0 - p.y, 1.0 - p.x);
            eIn = -eIn.yx;
            eOut = -eOut.yx;
        }
        pathIdx = pathIdx * 4.0 + sub;
    }

    float totalCells = pow(4.0, float(order));
    float dNorm = (pathIdx + 0.5) / totalCells;

    vec2 c0 = vec2(0.5);
    float dSegA = (dot(eIn, eIn) > 0.1) ? sdSeg(p, c0, c0 + 0.5 * eIn) : length(p - c0);
    float dSegB = (dot(eOut, eOut) > 0.1) ? sdSeg(p, c0, c0 + 0.5 * eOut) : length(p - c0);
    float curveDist = min(dSegA, dSegB) / scalePow;

    float lw = uLineWidth / max(scalePow * 0.28, 1.0);
    float aa = max(fwidth(curveDist), 0.001);
    float lineCore = smoothstep(lw + aa, max(lw * 0.15 - aa, 0.0), curveDist) * boxMask;
    float lineHalo = exp(-curveDist / max(lw * 2.8, 0.004)) * boxMask;

    float pulsePhase = fract(dNorm * uPulseCount - TIME * uSpeed * 0.25);
    float pulse = pow(smoothstep(0.32, 0.0, pulsePhase), 2.2) * (0.7 + 1.2 * bassReact);

    float geoAA = max(fwidth(geoArcDist), 0.0012);
    float perimeterArc = smoothstep(0.012 + geoAA, 0.001, geoArcDist) * (1.0 - rimMask * 0.75);
    float perimShimmer = perimeterArc * (0.35 + 1.1 * highReact);

    vec3 cIndigo = vec3(0.18, 0.22, 0.88);
    vec3 cCyan = vec3(0.06, 0.88, 1.0);
    vec3 cIce = vec3(0.92, 0.98, 1.0);

    vec3 col = mix(cIndigo, cCyan, clamp(lineCore * 0.8 + 0.35 * sin(dNorm * 6.28318 + loopT), 0.0, 1.0));
    col = col * (lineCore * 1.15 + lineHalo * 0.45) + cIce * pulse * (lineCore + lineHalo * 0.5);
    col += mix(cCyan, cIce, 0.5) * perimShimmer;
    col *= (0.65 + 0.85 * uGlow);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
