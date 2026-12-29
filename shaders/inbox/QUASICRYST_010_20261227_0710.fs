/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "12-fold dodecagonal quasicrystal interference mesh and glowing diffraction nodes with DMX perimeter rail chase [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

vec3 quasiPalette(float t) {
    vec3 a = vec3(0.42, 0.48, 0.62);
    vec3 b = vec3(0.45, 0.42, 0.36);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.05, 0.22, 0.55);
    return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
    float mid = pow(clamp(audioMed * uAudioGain, 0.0, 1.0), 2.5);
    float high = pow(clamp(audioHigh * uAudioGain, 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float drive = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));

    float breathe = 1.0 + 0.12 * sin(tau) + 0.18 * bass;
    vec2 p = uv * uScale * breathe;

    const int N_WAVES = 6;
    float waveSum = 0.0;
    float dualSum = 0.0;
    float phason = uPhasonShift + mid * 1.1;

    for (int i = 0; i < N_WAVES; i++) {
        float fi = float(i);
        float theta = fi * 0.52359877559 + 0.12 * sin(tau);
        vec2 dir = vec2(cos(theta), sin(theta));
        float phaseShift = drive + fi * phason * 1.0471975;
        float w = cos(dot(p, dir) + phaseShift);
        waveSum += w;
        dualSum += abs(w);
    }

    float normWave = waveSum / 6.0;
    float fw = max(fwidth(normWave), 0.0025);
    float ridgePrimary = smoothstep(fw * 2.4, 0.0, abs(normWave));
    float ridgeSecondary = smoothstep(fw * 2.0, 0.0, abs(abs(normWave) - 0.34));

    float nodePeak = pow(clamp((abs(waveSum) - 2.6) / 3.4, 0.0, 1.0), 4.0);
    float nodeSparkle = nodePeak * uNodeGain * (1.0 + 1.5 * high) * (0.65 + 0.35 * sin(dualSum * 3.0 - drive * 2.0));

    float r = length(uv);
    float ang = atan(uv.y, uv.x);
    float vig = smoothstep(0.92, 0.52, r);

    vec3 meshTone = quasiPalette(normWave * 1.4 + tau * 0.1);
    vec3 meshCol = meshTone * (ridgePrimary * 0.95 + ridgeSecondary * 0.45) * (0.6 + uGlow * 0.7);
    meshCol += vec3(0.95, 0.92, 0.78) * nodeSparkle * (1.1 + uGlow * 0.8);
    meshCol *= vig;

    float dodecaR = r * cos(mod(ang + 0.261799, 0.523598) - 0.261799);
    float railDist = abs(dodecaR - 0.45);
    float cellCount = 60.0;
    float cellIdx = floor((ang + 3.14159265) / 6.2831853 * cellCount);
    float cellLoc = fract((ang + 3.14159265) / 6.2831853 * cellCount) - 0.5;
    float cellHash = hash11(cellIdx + 41.2);
    float chase = pow(max(0.0, sin(cellHash * 6.2831853 + cellIdx * 0.2094 - drive * 2.0)), 6.0);
    float segCut = smoothstep(0.45, 0.24, abs(cellLoc));

    float railCore = exp(-railDist * 135.0) * (0.35 + 1.2 * chase);
    float railHalo = exp(-railDist * 22.0) * (0.1 + 0.55 * chase) * uGlow;
    vec3 railCol = mix(vec3(0.18, 0.65, 1.0), vec3(1.0, 0.86, 0.52), chase) * (railCore + railHalo) * segCut;

    vec3 col = meshCol + railCol;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
