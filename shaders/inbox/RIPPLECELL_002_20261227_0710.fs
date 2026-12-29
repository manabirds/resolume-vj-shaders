/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Multi-source squared-amplitude standing-wave interference quantized onto a diamond-square lattice with kaleidoscopic N-fold sector folding [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uSectorFold", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }
  ]
}*/
float shapedFft(float v) {
    return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col) {
    return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

float waveSum(vec2 p, float freq, float phase, float radExpand) {
    const int N_SRC = 5;
    float acc = 0.0;
    for (int i = 0; i < N_SRC; i++) {
        float a = float(i) * 1.25663706 + phase * 0.5;
        vec2 src = vec2(cos(a), sin(a)) * (0.48 + 0.22 * radExpand);
        acc += sin(length(p - src) * freq - phase * 2.0);
    }
    return acc / float(N_SRC);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = shapedFft(audioBass) * uAudioGain;
    float med  = shapedFft(audioMed) * uAudioGain;
    float high = shapedFft(audioHigh) * uAudioGain;

    float safeGap = max(uCenterGap, 0.35);
    float r = length(uv);
    float safeMask = smoothstep(safeGap * 0.94, safeGap * 1.06, r);
    float vignette = 1.0 - smoothstep(0.55, 0.92, r);

    float folds = max(floor(uSectorFold + 0.5), 3.0);
    float sector = 6.28318530718 / folds;
    float ang = atan(uv.y, uv.x + 1e-6);
    float foldAng = abs(mod(ang + 0.5 * sector, sector) - 0.5 * sector);
    vec2 kuv = vec2(cos(foldAng), sin(foldAng)) * r;

    float rotA = 0.78539816 + 0.25 * sin(loopPhase);
    mat2 rotD = mat2(cos(rotA), -sin(rotA), sin(rotA), cos(rotA));
    vec2 duv = rotD * kuv * uScale;
    vec2 cellCenter = (floor(duv) + 0.5) / uScale;
    vec2 cellUV = transpose(rotD) * cellCenter;

    float freq = uScale * 1.6;
    float wCont = waveSum(kuv, freq, loopPhase, bass);
    float wCell = waveSum(cellUV, freq, loopPhase, bass);

    float collapse = clamp(uCellCollapse * (0.65 + 0.55 * med), 0.0, 1.0);
    float ampCont = wCont * wCont;
    float ampCell = wCell * wCell;
    float energy = mix(ampCont, ampCell, collapse);

    vec2 f = fract(duv) - 0.5;
    float dBorder = 0.5 - max(abs(f.x), abs(f.y));
    float fw = max(fwidth(dBorder), 0.002);
    float cellMask = mix(1.0, smoothstep(0.035, 0.035 + fw * 1.8, dBorder), collapse * 0.85);

    float fringe = 0.06 * (0.4 + high);
    float wR = waveSum(kuv + vec2(fringe, 0.0), freq, loopPhase, bass);
    float wB = waveSum(kuv - vec2(fringe, 0.0), freq, loopPhase, bass);
    vec3 cyanMag = vec3(wR * wR, energy * 0.85, wB * wB);

    vec3 grad = mix(vec3(0.05, 0.85, 1.0), vec3(0.95, 0.22, 0.78), smoothstep(0.15, 0.75, energy));
    vec3 col = mix(grad * energy, cyanMag, 0.45 * high) * cellMask * uGlow * 1.8 * safeMask * vignette;

    col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.78);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = layer3Alpha(col);
    gl_FragColor = vec4(col, alpha);
}
