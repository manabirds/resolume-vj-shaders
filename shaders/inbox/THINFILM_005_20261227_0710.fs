/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Optical thin-film RGB interference ribbons with kaleidoscopic N-fold sector folding and center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uFoldSectors", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }
  ]
}*/
const float TAU = 6.28318530718;
const int RIBBONS = 4;

float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    float a = 2.51;
    float b = 0.03;
    float c = 2.43;
    float d = 0.59;
    float e = 0.14;
    return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

vec3 thinFilmSpectrum(float pathDiff) {
    vec3 lambda = vec3(0.650, 0.532, 0.455);
    vec3 phaseAngle = (TAU * pathDiff) / lambda;
    return 0.5 + 0.5 * cos(phaseAngle);
}

vec2 kaleidoFold(vec2 p, float sectors, float rotOffset) {
    float r = length(p);
    float a = atan(p.y, p.x) + rotOffset;
    float sector = TAU / max(sectors, 3.0);
    a = mod(a, sector);
    a = abs(a - sector * 0.5);
    return vec2(cos(a), sin(a)) * r;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = shapedFft(audioBass) * uAudioGain;
    float mid = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float safeGap = clamp(uCenterGap, 0.35, 0.80);
    float rad = length(uv);
    float centerMask = smoothstep(safeGap - 0.02, safeGap + 0.06, rad);

    float cyc = TIME * (TAU / 8.0);
    float drift = cyc * (1.0 + uSpeed * 0.7) + mid * 1.1;
    float sectors = floor(uFoldSectors + 0.5);
    vec2 fp = kaleidoFold(uv, sectors, cyc * 0.25);

    vec3 col = vec3(0.0);
    for (int i = 0; i < RIBBONS; i++) {
        float fi = float(i);
        float amp = 0.08 + 0.04 * fi + bass * 0.06;
        float freq = 5.5 + fi * 1.8;
        float waveY = sin(fp.x * freq - drift + fi * 1.2) * amp + 0.14 * cos(fp.x * 3.0 + cyc);
        float ribbonCenter = safeGap + 0.12 + fi * 0.085;
        float dRibbon = abs((fp.y + fp.x * 0.55) - (ribbonCenter + waveY));

        float aa = max(fwidth(dRibbon), 0.0025);
        float ribBody = smoothstep(0.048 + aa, 0.006, dRibbon);
        float fresnelEdge = exp(-dRibbon * 42.0) * (0.45 + high * 1.2);

        float pathDiff = uFilmThickness * (0.35 + 0.65 * (1.0 - ribBody) + 0.15 * sin(fp.x * 8.0 - cyc * 2.0 + fi));
        vec3 filmCol = thinFilmSpectrum(pathDiff);

        col += filmCol * (ribBody * 0.55 + fresnelEdge * (0.55 + uGlow * 0.75)) * (0.75 + bass * 0.45);
    }

    float hVignette = smoothstep(1.12, 0.48, abs(uv.x)) * smoothstep(1.18, 0.60, rad);
    col *= centerMask * hVignette;

    vec3 reinhard = (1.0 - exp(-col * 1.3));
    col = mix(acesApprox(col), reinhard, 0.2);
    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
