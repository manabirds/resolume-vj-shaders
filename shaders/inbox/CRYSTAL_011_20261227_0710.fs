/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Multi-faceted crystal refraction with multi-octave trigonometric warping, gradient-normalized iso-contours, RGB dispersion, and diamond specular glints",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

float warpValue(vec2 p, float phase) {
    vec2 w = p;
    const int OCT = 3;
    for (int i = 0; i < OCT; i++) {
        float fi = float(i) + 1.0;
        w += 0.28 * vec2(sin(w.y * fi + phase), cos(w.x * fi - phase)) / fi;
    }
    return sin(w.x * 1.4) * cos(w.y * 1.4);
}

float crystalFacet(vec2 uv, float scale, float phase, out vec3 facetNorm, out float isoContour) {
    vec2 p = uv * scale;
    vec2 skew = vec2(p.x * 1.1547, p.y + p.x * 0.57735);
    vec2 cell = floor(skew);
    vec2 f = fract(skew);
    float triDiag = step(f.y, f.x);
    vec2 rnd = hash22(cell + vec2(triDiag * 11.0, 0.0));

    float wVal = warpValue(p * 0.55 + rnd * 0.35, phase);
    float eps = 0.015;
    float gx = (warpValue((p + vec2(eps, 0.0)) * 0.55 + rnd * 0.35, phase) - wVal) / eps;
    float gy = (warpValue((p + vec2(0.0, eps)) * 0.55 + rnd * 0.35, phase) - wVal) / eps;
    float gradM = max(length(vec2(gx, gy)), 0.001);
    isoContour = exp(-abs(wVal) / gradM * 8.0);

    vec2 tilt = (rnd - 0.5) * 1.35 + vec2(triDiag - 0.5) * 0.45;
    facetNorm = normalize(vec3(tilt + vec2(sin(phase + rnd.x * 6.28), cos(phase + rnd.y * 6.28)) * 0.25, 1.0));
    float edgeD = min(min(f.x, 1.0 - f.x), min(f.y, abs(f.x - f.y)));
    return edgeD;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float hi  = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5);

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float breathe = 1.0 + 0.08 * sin(cyc) * uSpeed;
    float phase = cyc * gate + 0.6 * sin(cyc) * uSpeed;

    vec2 foldedUV = abs(uv) * breathe;
    vec3 nR, nG, nB;
    float isoR, isoG, isoB;

    float dR = crystalFacet(foldedUV + vec2(uDispersion, 0.0), uScale, phase, nR, isoR);
    float dG = crystalFacet(foldedUV, uScale, phase, nG, isoG);
    float dB = crystalFacet(foldedUV - vec2(uDispersion, 0.0), uScale, phase, nB, isoB);

    vec3 light1 = normalize(vec3(cos(phase), sin(phase), 0.85));
    vec3 light2 = normalize(vec3(-sin(phase * 0.5), cos(phase * 0.5), 0.72));

    vec3 diffSpec = vec3(
        max(dot(nR, light1), 0.0) + 0.6 * max(dot(nR, light2), 0.0),
        max(dot(nG, light1), 0.0) + 0.6 * max(dot(nG, light2), 0.0),
        max(dot(nB, light1), 0.0) + 0.6 * max(dot(nB, light2), 0.0)
    );

    float glintR = pow(max(dot(nR, light1), 0.0), 22.0);
    float glintG = pow(max(dot(nG, light1), 0.0), 22.0);
    float glintB = pow(max(dot(nB, light1), 0.0), 22.0);
    vec3 diamondGlint = vec3(glintR, glintG, glintB) * uSparkle * (1.0 + 2.4 * hi);

    vec3 deepSapphire = vec3(0.03, 0.08, 0.28);
    vec3 elecCyan     = vec3(0.08, 0.86, 1.0);
    vec3 prismMagenta = vec3(0.95, 0.18, 0.75);

    vec3 bodyCol = mix(deepSapphire, elecCyan, clamp(diffSpec.g * 0.75, 0.0, 1.0));
    bodyCol = mix(bodyCol, prismMagenta, clamp(abs(diffSpec.r - diffSpec.b) * 2.5 + med * 0.35, 0.0, 1.0));

    float ridgeLine = 1.0 - smoothstep(0.0, max(fwidth(dG), 0.002) * 2.0 + 0.015, dG);
    vec3 isoCol = vec3(isoR, isoG, isoB) * vec3(0.45, 0.85, 1.0) * 0.55;
    vec3 col = bodyCol + isoCol + diamondGlint + vec3(0.85, 0.96, 1.0) * ridgeLine * (0.35 + 0.65 * hi);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
