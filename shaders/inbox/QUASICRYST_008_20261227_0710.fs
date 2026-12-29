/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh and diffraction lattice nodes with kaleidoscopic sector folding.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.70 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

vec2 dodecaFold(vec2 uv, float spin) {
    float r = length(uv);
    float a = atan(uv.y, uv.x + 1e-6) + spin;
    float sec = TAU / 12.0;
    a = abs(mod(a, sec) - 0.5 * sec);
    return r * vec2(cos(a), sin(a));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float r = length(uv);
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.075, r);

    vec2 p = dodecaFold(uv, tLoop * 0.125) * uScale * (1.0 + 0.12 * bass);

    float waveSum = 0.0;
    float dualRidges = 0.0;
    float phason = uPhasonShift * PI + tLoop + mid * 2.2;

    const int N_WAVES = 6;
    for (int i = 0; i < N_WAVES; i++) {
        float fi = float(i);
        float theta = fi * (PI / 6.0);
        vec2 dir = vec2(cos(theta), sin(theta));
        // Golden-ratio irrational phason offset across wave vectors
        float phiOffset = phason * (1.0 + 0.6180339887 * mod(fi, 3.0));
        float arg = dot(p, dir) * PI + phiOffset;
        float w = cos(arg);
        waveSum += w;

        // Sharp dual-grid contour at cos(arg) == 0 crossings
        float fw = max(fwidth(w), 0.0025);
        float ridge = 1.0 - smoothstep(0.0, fw * 1.9, abs(w));
        dualRidges += ridge;
    }

    float normSum = waveSum / 6.0;
    float fwSum = max(fwidth(normSum), 0.002);
    float meshContour = 1.0 - smoothstep(0.0, fwSum * 2.2, abs(abs(normSum) - 0.18));

    // Constructive diffraction star nodes at high-symmetry lattice peaks
    float peak = clamp(abs(normSum), 0.0, 1.0);
    float diffNodes = pow(peak, 4.5) * uNodeGain * (0.75 + 1.45 * high + 0.5 * bass);

    vec3 gridCol = mix(vec3(0.08, 0.85, 1.0), vec3(0.95, 0.72, 0.24), smoothstep(0.35, 0.9, r));
    vec3 nodeCol = mix(vec3(0.55, 0.25, 1.0), vec3(1.0, 0.96, 0.88), pow(peak, 2.0));

    float meshIntensity = (dualRidges * 0.24 + meshContour * 0.85) * (0.65 + uGlow);
    vec3 col = gridCol * meshIntensity + nodeCol * diffNodes * (0.8 + uGlow * 0.9);
    col *= safeMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
