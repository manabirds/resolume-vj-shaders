/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference lattice with hexagonal folding, sparse cell firing, diagonal phase wave, and diffraction nodes",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hashHex(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med  = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float phaseAnim = cyc * gate + 0.8 * sin(cyc) * uSpeed;

    float diagWave = exp(-pow(sin((uv.x - uv.y) * 2.8 - phaseAnim), 2.0) * 5.0);

    float breathe = 1.0 + 0.12 * sin(cyc) * uSpeed + 0.22 * bass;
    vec2 p = uv * uScale * breathe;

    vec2 triP = vec2(p.x * 0.8660254 + p.y * 0.5, -p.x * 0.5 + p.y * 0.8660254);
    vec2 hexId = floor(triP * 0.75);
    float sparseCell = smoothstep(0.42, 0.88, hashHex(hexId));
    float hexAngle = atan(p.y, p.x);
    float sectorFold = abs(mod(hexAngle + 0.5235987, 1.0471975) - 0.5235987);
    vec2 foldedUV = length(p) * vec2(cos(sectorFold), sin(sectorFold));

    const int N_WAVES = 6;
    float waveSum = 0.0;
    float goldenSum = 0.0;
    float phason = uPhasonShift * (1.0 + 0.65 * sin(cyc) * uSpeed) + med * 1.4;

    for (int i = 0; i < N_WAVES; i++) {
        float fi = float(i);
        float theta = fi * 0.5235987756 + 0.12 * sin(cyc) * uSpeed;
        vec2 dir = vec2(cos(theta), sin(theta));
        float arg1 = dot(p, dir) + phason * cos(fi * 1.0471975 + phaseAnim);
        float arg2 = dot(foldedUV, dir) * 1.6180339887 - phason * 0.5;
        waveSum += cos(arg1);
        goldenSum += cos(arg2);
    }

    float ridge1 = abs(waveSum) / max(fwidth(waveSum), 0.0015);
    float ridge2 = abs(goldenSum) / max(fwidth(goldenSum), 0.0015);
    float meshLine = 1.0 - smoothstep(0.0, 1.8, min(ridge1, ridge2 * 1.25));

    float peakNorm = clamp(abs(waveSum) / 6.0, 0.0, 1.0);
    float diffNode = pow(peakNorm, 4.5) * uNodeGain * (1.0 + 1.5 * high + 0.9 * diagWave);
    float meshGlow = exp(-abs(waveSum) * 1.9) * uGlow * (0.45 + 0.55 * sparseCell + 0.5 * diagWave);

    vec3 cyanMesh = vec3(0.08, 0.85, 1.0);
    vec3 goldNode = vec3(1.0, 0.78, 0.25);
    vec3 violetRim = vec3(0.78, 0.22, 0.95);

    vec3 meshCol = mix(cyanMesh, violetRim, 0.5 + 0.5 * sin(goldenSum * 0.5 + diagWave * 2.0));
    vec3 col = meshCol * (meshLine * 0.95 + meshGlow * 0.65);
    col += mix(goldNode, vec3(1.0), 0.45) * diffNode;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
