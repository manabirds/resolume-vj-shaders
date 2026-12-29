/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "12-fold dodecagonal quasicrystal interference mesh and diffraction star nodes with polar log-spiral symmetry [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpiralWarp", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float boostFft(float x) {
    return pow(clamp(x, 0.0, 1.0), 2.5);
}

vec3 crystalSpectrum(float x) {
    vec3 c1 = vec3(0.08, 0.88, 1.0);
    vec3 c2 = vec3(0.52, 0.25, 0.98);
    vec3 c3 = vec3(1.0, 0.78, 0.32);
    return mix(mix(c1, c2, smoothstep(0.0, 0.55, x)), c3, smoothstep(0.55, 1.0, x));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float cyc = (uSpeed <= 0.001) ? 0.0 : max(1.0, floor(uSpeed * 4.0 + 0.5));
    float loopPhase = fract(TIME / 8.0) * 6.28318530718 * cyc;

    float bass = boostFft(audioBass) * uAudioGain;
    float med  = boostFft(audioMed) * uAudioGain;
    float high = boostFft(audioHigh) * uAudioGain;

    float r = length(uv);
    float ang = atan(uv.y, uv.x + 1e-6);
    float logR = log(max(r, 0.015));

    float spiralMod = uSpiralWarp * 0.55 * sin(logR * 5.0 - ang * 3.0 + loopPhase);
    float counterInterf = 0.5 + 0.5 * cos(logR * 4.0 + ang * 3.0 - loopPhase);
    float beatRipple = sin(r * 9.0 - loopPhase * 2.0) * (0.35 + 0.9 * bass);

    float breathScale = uScale * (1.0 + 0.14 * bass * sin(loopPhase));
    vec2 p = uv * breathScale * 3.14159265;
    float phason = uPhasonShift * (0.8 + 0.75 * med);

    const int N_WAVES = 6;
    float sumCos = 0.0;
    float ridgeAccum = 0.0;
    float ridgeTint = 0.0;

    for (int i = 0; i < N_WAVES; i++) {
        float fi = float(i);
        float theta = fi * 0.5235987756 + 0.08 * uSpiralWarp * sin(loopPhase);
        vec2 k = vec2(cos(theta), sin(theta));
        float wavePhase = dot(p, k) + phason * cos(fi * 2.0943951 + loopPhase) + spiralMod + 0.3 * beatRipple;
        float w = cos(wavePhase);
        float fw = max(fwidth(w), 0.002);
        float line = 1.0 - smoothstep(0.0, fw * 2.3, abs(w));
        float halo = exp(-abs(w) * 10.0) * 0.22;
        ridgeAccum += (line + halo) * (0.75 + 0.35 * counterInterf);
        ridgeTint += (line + halo) * (fi / 5.0);
        sumCos += w;
    }

    float normPeak = abs(sumCos) / 6.0;
    float starNodes = pow(clamp(normPeak, 0.0, 1.0), 4.5) * uNodeGain * (1.1 + 1.4 * high);
    float dualMesh = ridgeAccum * 0.28 * uGlow;

    vec3 meshCol = crystalSpectrum(clamp(ridgeTint / max(ridgeAccum, 1e-4), 0.0, 1.0)) * dualMesh;
    vec3 nodeCol = mix(vec3(0.85, 0.96, 1.0), vec3(1.0, 0.85, 0.45), counterInterf) * starNodes * 1.6;
    vec3 col = (meshCol + nodeCol) * (0.85 + 0.4 * max(beatRipple, 0.0));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
