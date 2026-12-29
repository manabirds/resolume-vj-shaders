/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Deep-sea dual-layer perspective optical caustic network with hexagonal refraction cells, cell-hash sparsity, diagonal phase wave, volumetric fog, and RGB prism dispersion.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
    p = fract(p * vec2(317.13, 193.71));
    p += dot(p, p + 61.87);
    return fract(p.x * p.y);
}

vec2 hexCellMod(vec2 p) {
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(p, r) - h;
    vec2 b = mod(p - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = p - gv;
    float edge = max(abs(gv.x), dot(abs(gv), normalize(r)));
    return vec2(hash21(id), smoothstep(0.49, 0.25, edge));
}

float causticLayer(vec2 p, float t, float focusPow) {
    float ridge = 0.0;
    vec2 q = p;
    const int WAVES = 7;
    for (int i = 0; i < WAVES; i++) {
        float fi = float(i);
        float ang = fi * 0.8975979 + 0.15 * sin(t + fi);
        vec2 dir = vec2(cos(ang), sin(ang));
        float phase = dot(q, dir) * (1.2 + 0.22 * fi) + t * (1.0 + 0.2 * fi);
        ridge += sin(phase) * cos(dot(q, vec2(-dir.y, dir.x)) * 1.15 - t * 0.7);
        q = rot2(0.45) * q * 1.07 + vec2(0.21, -0.17);
    }
    ridge /= float(WAVES);
    return pow(1.0 / (abs(ridge) + 0.04), focusPow) * 0.045;
}

vec3 sampleDispersion(vec2 p, float t, float disp, float focusPow) {
    vec2 shift = normalize(vec2(1.0, 0.6)) * disp;
    float r = causticLayer(p + shift, t, focusPow);
    float g = causticLayer(p, t, focusPow);
    float b = causticLayer(p - shift, t, focusPow);
    return vec3(r, g, b);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = TIME * uSpeed * 0.78539816339;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    vec2 drift = vec2(0.35 * sin(loopT) + 0.25 * med, 0.28 * cos(loopT));
    float zNear = 1.0 / (0.65 + abs(uv.y) * 0.85);
    float zFar = 1.0 / (1.15 + abs(uv.y + 0.25) * 0.95);

    vec2 pNear = (uv * zNear + drift) * uScale;
    vec2 pFar = (rot2(0.32) * uv * zFar - drift * 0.65) * (uScale * 1.45);

    vec2 hexCell = hexCellMod(pNear * 0.65);
    float sparseCell = smoothstep(0.24, 0.82, hexCell.x) * hexCell.y;
    float diagWave = 0.5 + 0.5 * sin(dot(uv, normalize(vec2(0.75, 0.66))) * 5.5 - loopT * 2.0);
    float waveBoost = pow(diagWave, 2.0);

    float focusPow = uFocus + 0.35 * bass;
    float disp = uDispersion * (1.0 + 1.6 * high);

    vec3 cNear = sampleDispersion(pNear, loopT, disp, focusPow);
    vec3 cFar = sampleDispersion(pFar, loopT * 0.75 + 1.4, disp * 1.4, focusPow * 0.9);

    float fogNear = exp(-0.45 * length(uv));
    float fogFar = exp(-0.95 * (abs(uv.y) + 0.35));

    vec3 abyssBg = mix(vec3(0.01, 0.04, 0.11), vec3(0.03, 0.18, 0.32), fogNear * 0.85);
    vec3 tintNear = vec3(0.16, 0.92, 1.0) * cNear * fogNear;
    vec3 tintFar = vec3(0.14, 0.45, 0.95) * cFar * fogFar * 0.7;

    vec3 col = abyssBg + (tintNear + tintFar) * (0.7 + 0.8 * uGlow) * (1.0 + 0.75 * bass);
    col += vec3(0.35, 0.95, 0.88) * sparseCell * waveBoost * cNear * 0.55;
    col += vec3(0.8, 0.95, 1.0) * pow(max(cNear.g, 0.0), 1.6) * (0.15 + 0.65 * high);

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
