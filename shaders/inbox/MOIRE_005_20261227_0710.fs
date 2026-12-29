/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast polar concentric Moire waves and rotating grid with hexagonal lattice folding, cell-hash sparsity, and diagonal phase wave",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hashTri(vec2 p) {
    vec3 q = fract(vec3(p.xyx) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float fft = pow(clamp(max(uAudioFFT, audioBass), 0.0, 1.0), 2.5);
    float hi  = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

    float cyc = 6.28318530718 * fract(TIME / 8.0);
    float gate = smoothstep(0.0, 0.05, uSpeed);
    float phaseAnim = cyc * gate + 0.65 * sin(cyc) * uSpeed;

    float diagWave = exp(-pow(sin((uv.x * 0.707 + uv.y * 0.707) * 3.5 - phaseAnim), 2.0) * 5.0);

    vec2 cOffset = vec2(cos(phaseAnim), sin(phaseAnim)) * uOffset * (0.45 + 0.35 * fft);
    float r1 = length(uv - cOffset);
    float r2 = length(uv + cOffset);

    float rotA = 0.55 * sin(cyc) * uSpeed + fft * 0.4;
    float cs = cos(rotA), sn = sin(rotA);
    vec2 ruv = mat2(cs, -sn, sn, cs) * uv;

    vec2 hexCell = floor(vec2(ruv.x * 1.1547, ruv.y + ruv.x * 0.57735) * 4.5);
    float sparseGate = smoothstep(0.28, 0.85, hashTri(hexCell));
    float triFold = abs(fract(ruv.x * 3.0 + abs(ruv.y) * 1.73205) - 0.5);

    float polarWave1 = sin(r1 * uDensity - phaseAnim);
    float polarWave2 = sin(r2 * uDensity + phaseAnim);
    float lineGrid   = sin((ruv.x + 0.25 * triFold) * uDensity);

    float fw1 = max(fwidth(polarWave1), 0.002);
    float fwG = max(fwidth(lineGrid), 0.002);

    float beamPolar = exp(-abs(polarWave1 + polarWave2) * uSharpness * 0.5 / (1.0 + fw1 * 2.0));
    float beamGrid  = exp(-abs(lineGrid) * uSharpness / (1.0 + fwG * 2.0));
    float moireBeat = beamPolar * beamGrid * 1.6 + 0.35 * min(beamPolar, beamGrid);

    vec3 cyanLaser = vec3(0.05, 0.95, 0.88);
    vec3 magentaLaser = vec3(1.0, 0.14, 0.62);
    vec3 hotCore = vec3(1.0, 0.96, 0.85);

    vec3 beamCol = mix(cyanLaser, magentaLaser, 0.5 + 0.5 * sin(r1 * 8.0 - phaseAnim));
    vec3 col = beamCol * moireBeat * (0.45 + 0.75 * sparseGate + 0.85 * diagWave);
    col += hotCore * pow(clamp(moireBeat, 0.0, 1.0), 3.0) * (0.4 + 1.4 * fft + 0.9 * hi);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
