/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "CRYSTAL - Layer 4 faceted crystal refraction with dual-layer Z-parallax optical interference planes, 3-wavelength RGB chromatic dispersion, depth fog, and diamond sparkles.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uDepthFog", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int FOLDS = 5;

vec2 hash22(vec2 p) {
    vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.xx + p3.yz) * p3.zy);
}

vec4 evalCrystalPlane(vec2 uv, float scale, float phase, float sparkleGain, float highBoost) {
    vec2 p = uv * scale;
    float foldAngle = 0.523598 + 0.12 * sin(phase);
    mat2 rotFold = mat2(cos(foldAngle), -sin(foldAngle), sin(foldAngle), cos(foldAngle));

    float minRidge = 10.0;
    vec2 cellSum = vec2(0.0);
    for (int i = 0; i < FOLDS; i++) {
        p = rotFold * p;
        p = abs(p) - vec2(0.75, 0.62);
        float ridge = min(abs(p.x), abs(p.y));
        minRidge = min(minRidge, ridge);
        cellSum += floor(p * 2.0) * 0.35;
    }

    vec2 h = hash22(cellSum + vec2(1.7, 3.1));
    vec3 facetN = normalize(vec3((h - 0.5) * 1.8, 0.72));
    vec3 lightA = normalize(vec3(cos(phase), sin(phase * 1.5), 0.75));
    vec3 lightB = normalize(vec3(-sin(phase * 0.8), cos(phase), 0.65));

    float diff = max(dot(facetN, lightA), 0.0) * 0.65 + max(dot(facetN, lightB), 0.0) * 0.45;
    float glint = pow(max(dot(facetN, normalize(lightA + vec3(0.0, 0.0, 1.0))), 0.0), 22.0)
                * sparkleGain * (0.65 + 1.45 * highBoost);
    float edgeHighlight = exp(-minRidge * 14.0);

    return vec4(diff, glint, edgeHighlight, h.x);
}

vec3 crystalSpectralColor(float id, float diff, float edge) {
    vec3 sapphire = vec3(0.05, 0.16, 0.52);
    vec3 elecCyan = vec3(0.06, 0.86, 1.0);
    vec3 magenta = vec3(0.88, 0.22, 0.92);
    vec3 pearl = vec3(0.96, 0.98, 1.0);

    vec3 base = mix(sapphire, elecCyan, smoothstep(0.15, 0.75, id));
    base = mix(base, magenta, smoothstep(0.55, 0.95, fract(id * 2.3)));
    return base * (0.28 + 0.9 * diff) + mix(elecCyan, pearl, 0.5) * edge * 0.75;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float high = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);
    float phase = tau8 * max(0.25, uSpeed);

    vec2 parallax1 = 0.08 * vec2(cos(phase), sin(phase));
    vec2 parallax2 = -0.05 * vec2(sin(phase), cos(phase));

    vec4 fR = evalCrystalPlane(uv * (1.0 - uDispersion) + parallax1, uScale, phase, uSparkle, high);
    vec4 fG = evalCrystalPlane(uv + parallax1, uScale, phase, uSparkle, high);
    vec4 fB = evalCrystalPlane(uv * (1.0 + uDispersion) + parallax1, uScale, phase, uSparkle, high);

    vec4 bPlane = evalCrystalPlane(uv * 1.45 + parallax2, uScale * 1.35, -phase * 0.5, uSparkle * 0.8, high);

    vec3 fgCol = vec3(
        crystalSpectralColor(fR.w, fR.x, fR.z).r,
        crystalSpectralColor(fG.w, fG.x, fG.z).g,
        crystalSpectralColor(fB.w, fB.x, fB.z).b
    );
    vec3 bgCol = crystalSpectralColor(bPlane.w, bPlane.x, bPlane.z);

    float interference = 0.5 + 0.5 * cos((fG.z - bPlane.z) * 10.0 + phase);
    float fogFactor = exp(-0.85 * uDepthFog);
    vec3 col = mix(bgCol * fogFactor, fgCol, 0.62) + vec3(0.2, 0.72, 1.0) * interference * 0.14;

    float diamondFlash = (fG.y + bPlane.y * fogFactor * 0.6) * (0.65 + 0.7 * uSparkle);
    col += vec3(0.95, 0.98, 1.0) * diamondFlash;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
