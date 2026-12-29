/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Lightweight SDF raymarched Mandelbox KIFS fractal interior with hyperbolic circle-inversion folding, geodesic arcs, and orbit trap shading [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uHyperFold", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCamDepth", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

vec3 mapMandelbox(vec3 pos, float foldScale) {
    vec3 p = pos;
    float dr = 1.0;

    float rPre = max(dot(p, p), 1e-5);
    if (rPre < 1.35 && uHyperFold > 0.001) {
        float kPre = mix(1.0, 1.25 / rPre, uHyperFold * 0.42);
        p *= kPre;
        dr *= kPre;
    }

    float minTrap = 100.0;
    float geoArc = 100.0;
    const float minR2 = 0.25;
    const float fixedR2 = 1.0;
    const int KIFS_ITERS = 6;

    for (int i = 0; i < KIFS_ITERS; i++) {
        p = clamp(p, -1.0, 1.0) * 2.0 - p;
        float r2 = max(dot(p, p), 1e-5);
        if (r2 < minR2) {
            float temp = fixedR2 / minR2;
            p *= temp;
            dr *= temp;
        } else if (r2 < fixedR2) {
            float temp = fixedR2 / r2;
            p *= temp;
            dr *= temp;
        }
        p = p * foldScale + pos;
        dr = dr * abs(foldScale) + 1.0;
        minTrap = min(minTrap, r2);
        geoArc = min(geoArc, abs(sqrt(r2) - 0.72));
    }

    float dist = length(p) / max(abs(dr), 1e-4);
    return vec3(dist, minTrap, geoArc);
}

vec3 calcNormal(vec3 p, float foldScale) {
    const float e = 0.0025;
    vec2 k = vec2(1.0, -1.0);
    return normalize(
        k.xyy * mapMandelbox(p + k.xyy * e, foldScale).x +
        k.yyx * mapMandelbox(p + k.yyx * e, foldScale).x +
        k.yxy * mapMandelbox(p + k.yxy * e, foldScale).x +
        k.xxx * mapMandelbox(p + k.xxx * e, foldScale).x
    );
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = shapedFft(audioBass) * uAudioGain;
    float med  = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float foldScale = uScale + 0.14 * med + 0.08 * bass * sin(loopPhase);
    float camR = 2.6 - 0.85 * uCamDepth + 0.25 * cos(loopPhase);
    vec3 ro = vec3(cos(loopPhase) * camR, sin(loopPhase * 2.0) * 0.45, sin(loopPhase) * camR);
    vec3 ta = vec3(0.0, 0.0, 0.0);
    vec3 fw = normalize(ta - ro);
    vec3 rt = normalize(cross(vec3(0.0, 1.0, 0.0), fw));
    vec3 up = cross(fw, rt);
    vec3 rd = normalize(fw * 1.45 + rt * uv.x + up * uv.y);

    float t = 0.0;
    vec3 res = vec3(0.0);
    bool hit = false;
    const int MAX_STEPS = 42;

    for (int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * t;
        res = mapMandelbox(p, foldScale);
        if (res.x < 0.0022 || t > 9.0) {
            hit = (res.x < 0.0022);
            break;
        }
        t += res.x * 0.72;
    }

    vec3 col = vec3(0.02, 0.02, 0.06);
    if (hit) {
        vec3 p = ro + rd * t;
        vec3 N = calcNormal(p, foldScale);
        vec3 L = normalize(vec3(cos(loopPhase + 0.8), 0.7, sin(loopPhase + 0.8)));
        float diff = max(dot(N, L), 0.0);
        float fres = pow(1.0 - max(dot(N, -rd), 0.0), 3.0);

        float trapT = clamp(sqrt(res.y) * 1.35 + uOrbitTint * 0.3, 0.0, 1.0);
        vec3 indigo = vec3(0.07, 0.05, 0.28);
        vec3 cyan   = vec3(0.08, 0.85, 0.98);
        vec3 mag    = vec3(0.95, 0.22, 0.72);
        vec3 surf = mix(indigo, cyan, smoothstep(0.0, 0.65, trapT));
        surf = mix(surf, mag, fres * 0.75);

        float perimShimmer = exp(-res.z * 20.0) * (0.45 + 1.25 * high);
        col = surf * (0.25 + 1.25 * diff) + mag * fres * uGlow + cyan * perimShimmer;
        col *= exp(-t * 0.18);
    } else {
        float halo = exp(-res.z * 8.0) * 0.25 * uGlow;
        col += vec3(0.12, 0.45, 0.92) * halo * (0.5 + bass);
    }

    col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.78);
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
