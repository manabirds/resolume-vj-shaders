/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bessel circular membrane cymatics standing-wave nodal filaments with hexagonal lattice folding, cell-hash sparsity, diagonal phase wave, and center safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRadialFreq", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uAngularOrder", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    p = fract(p * vec2(173.41, 297.83));
    p += dot(p, p + 57.19);
    return fract(p.x * p.y);
}

float besselAsymp(float x, float n) {
    float safeX = max(x, 0.25);
    float amp = sqrt(2.0 / (3.14159265 * safeX));
    float env = smoothstep(0.0, 1.4, x);
    return mix(cos(x * 0.65), amp * cos(safeX - n * 1.5707963 - 0.78539816), env);
}

vec2 hexSparseMod(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = p - gv;
    float sparsity = smoothstep(0.28, 0.80, hash21(id));
    float hexDist = max(abs(gv.x), dot(abs(gv), normalize(r)));
    return vec2(sparsity, smoothstep(0.42, 0.12, hexDist));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float safeRadius = max(uCenterGap, 0.35);
    float r = length(uv);
    float centerMask = smoothstep(safeRadius - 0.03, safeRadius + 0.06, r);
    float outerFade = smoothstep(1.15, 0.72, r);

    vec2 p = rot2(loopT * 0.25 + med * 0.5) * uv;
    float theta = atan(p.y, p.x);

    vec2 hexData = hexSparseMod(p * 5.2);
    float diagWave = 0.5 + 0.5 * sin(dot(uv, normalize(vec2(0.84, 0.54))) * 6.0 - loopT * 3.0);
    float waveMask = pow(diagWave, 2.0);

    float val = 0.0;
    float overtone = 0.0;
    float kBase = uRadialFreq * (1.0 + 0.18 * bass);
    float nBase = floor(uAngularOrder + 0.5);

    const int MODES = 5;
    for (int m = 0; m < MODES; m++) {
        float fm = float(m);
        float k = kBase * (0.75 + 0.28 * fm);
        float n = nBase + fm * 2.0 - 2.0;
        float phi = loopT * (1.0 + 0.5 * fm) + med * (1.2 + fm * 0.3);
        float jn = besselAsymp(k * max(r - safeRadius * 0.45, 0.02), n);
        float modeTerm = jn * cos(n * theta + phi);
        float w = 1.0 / (1.0 + fm * 0.55);
        val += modeTerm * w;
        overtone += abs(modeTerm) * (0.25 + 0.75 * high) * w;
    }

    val += 0.12 * (hexData.x * hexData.y) * sin(loopT * 2.0 + r * 10.0);

    float gradNorm = max(fwidth(val), 1e-4);
    float nodalDist = abs(val) / gradNorm;
    float filament = smoothstep(1.75, 0.0, nodalDist);
    float halo = exp(-nodalDist * 0.35) * (0.45 + 0.55 * waveMask);

    vec3 colInner = vec3(0.18, 0.92, 1.0);
    vec3 colMid = vec3(0.28, 0.42, 1.0);
    vec3 colOuter = vec3(0.95, 0.55, 0.98);

    vec3 col = mix(colInner, colMid, smoothstep(safeRadius, 0.85, r));
    col = mix(col, colOuter, waveMask * 0.65);
    col *= (filament * 1.4 + halo * 0.55) * (0.65 + 0.85 * uGlow);
    col += vec3(0.85, 0.96, 1.0) * overtone * filament * (0.35 + high);
    col += vec3(0.25, 0.85, 1.0) * hexData.x * hexData.y * waveMask * 0.35;

    col *= centerMask * outerFade;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
