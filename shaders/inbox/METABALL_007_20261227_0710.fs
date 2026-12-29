/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "METABALL - Layer 4 liquid-chrome metaballs with analytical normals, studio cosine reflections, trig-warped gradient-normalized iso-contour filaments, and harmonic breathing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uContourGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
const float TAU = 6.28318530718;
const int MAX_BLOBS = 10;

vec3 studioCosinePalette(float t) {
    vec3 a = vec3(0.45, 0.48, 0.56);
    vec3 b = vec3(0.45, 0.42, 0.44);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.55, 0.18, 0.35);
    return a + b * cos(TAU * (c * t + d));
}

vec2 metaDomainWarp(vec2 p, float phase) {
    vec2 w = p;
    for (int oct = 0; oct < 3; oct++) {
        float k = 2.8 * pow(1.75, float(oct));
        w += (0.018 / pow(1.9, float(oct))) * vec2(
            sin(w.y * k + phase * float(oct + 1)),
            cos(w.x * k - phase * float(oct + 1))
        );
    }
    return w;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float low = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float phase = tau8 * max(0.25, floor(uSpeed + 0.5));
    float breath = 1.0 + 0.09 * sin(tau8 * 2.0);

    vec2 pWarped = metaDomainWarp(uv, phase);

    float phi = 0.0;
    vec2 gradPhi = vec2(0.0);
    float eps = max(uSmoothness * 0.25, 0.008);
    float activeCount = floor(uBlobCount + 0.5);

    for (int i = 0; i < MAX_BLOBS; i++) {
        float fi = float(i);
        float weight = step(fi + 0.5, activeCount);
        float orbA = phase + fi * 1.17;
        float orbB = phase * 2.0 - fi * 0.83;

        vec2 center = vec2(
            0.36 * cos(orbA) + 0.12 * sin(orbB),
            0.28 * sin(orbA * 1.0 + 0.7) + 0.11 * cos(orbB)
        );
        float rad = (0.145 + 0.025 * sin(fi * 2.1 + tau8 * 2.0)) * breath * (1.0 + 0.28 * low);
        float r2 = rad * rad * weight;

        vec2 d = pWarped - center;
        float denom = dot(d, d) + eps;
        phi += r2 / denom;
        gradPhi += (-2.0 * r2 * d) / (denom * denom);
    }

    float thresh = 1.0 / max(uSmoothness * 5.2, 0.35);
    float surfaceMask = smoothstep(thresh - 0.18, thresh + 0.22, phi);

    float gradLen = max(length(gradPhi), 0.0001);
    vec3 N = normalize(vec3(-gradPhi * 0.32, max(1.0 - min(phi, 1.5) * 0.35, 0.25)));
    vec3 I = normalize(vec3(uv * 0.5, -1.0));
    vec3 R = reflect(I, N);

    float envCoord = R.y * 0.65 + R.x * 0.35 + phase * 0.05;
    vec3 chromeRefl = studioCosinePalette(envCoord);
    chromeRefl = pow(max(chromeRefl, vec3(0.0)), vec3(uChromeContrast));

    float fresnel = pow(1.0 - max(dot(-I, N), 0.0), 3.0);
    vec3 neonRim = mix(vec3(0.06, 0.92, 1.0), vec3(0.68, 0.24, 1.0), 0.5 + 0.5 * sin(R.x * 3.0 + tau8));

    float isoVal = sin(phi * 3.8 - phase);
    float isoDist = abs(isoVal) / max(gradLen * 3.8, 0.0001);
    float isoFilament = exp(-isoDist * 26.0) * uContourGlow;

    vec3 bgField = vec3(0.015, 0.02, 0.045) + neonRim * isoFilament * (0.28 + 0.65 * low);
    vec3 ballCol = chromeRefl * (0.85 + 0.45 * fresnel) + neonRim * fresnel * (0.65 + 1.25 * low);
    vec3 col = mix(bgField, ballCol, surfaceMask);
    col += neonRim * isoFilament * 0.22 * surfaceMask;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
