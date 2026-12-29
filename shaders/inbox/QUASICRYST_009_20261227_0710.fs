/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh with multi-octave trigonometric domain warp, iso-contour filaments, and glowing diffraction lattice nodes","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.45,"MIN":0.0,"MAX":2.0},{"NAME":"uScale","TYPE":"float","DEFAULT":6.0,"MIN":2.0,"MAX":14.0},{"NAME":"uPhasonShift","TYPE":"float","DEFAULT":0.5,"MIN":0.0,"MAX":2.0},{"NAME":"uNodeGain","TYPE":"float","DEFAULT":0.9,"MIN":0.0,"MAX":1.5},{"NAME":"uGlow","TYPE":"float","DEFAULT":0.85,"MIN":0.0,"MAX":1.5},{"NAME":"uAudioGain","TYPE":"float","DEFAULT":0.75,"MIN":0.0,"MAX":2.0}]}*/
vec2 quasiTrigWarp(vec2 p, float tau8, float breath) {
    vec2 w = p;
    float amp = 0.04 * (0.6 + 0.4 * breath);
    for (int oct = 0; oct < 3; oct++) {
        float fo = float(oct);
        float f = 2.1 + fo * 1.65;
        float ca = cos(0.785 * fo);
        float sa = sin(0.785 * fo);
        vec2 rp = vec2(ca * w.x - sa * w.y, sa * w.x + ca * w.y);
        w += amp * vec2(sin(rp.y * f + tau8 * (1.0 + fo)), cos(rp.x * f - tau8 * (1.0 + fo)));
        amp *= 0.5;
    }
    return w;
}

float quasiIsoContour(float val, float freq, float widthPx) {
    float s = val * freq;
    float d = abs(fract(s + 0.5) - 0.5);
    float g = max(length(vec2(dFdx(s), dFdy(s))), 0.0005);
    return 1.0 - smoothstep(widthPx * 0.35, widthPx * 1.6, d / g);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tau8 = TIME * 0.78539816339;
    float breath = 0.5 + 0.5 * sin(tau8);
    float animT = TIME * uSpeed;

    float scaleDyn = uScale * (1.0 + 0.14 * breath + 0.28 * bass);
    vec2 pos = quasiTrigWarp(uv, tau8, breath) * scaleDyn;

    const int N_WAVES = 6;
    float sumCos = 0.0;
    float sumSin = 0.0;
    float dualGrid = 0.0;

    for (int i = 0; i < N_WAVES; i++) {
        float fi = float(i);
        float theta = fi * 0.52359877559;
        vec2 dir = vec2(cos(theta), sin(theta));
        float phason = uPhasonShift * sin(animT * 1.5707963 + fi * 1.04719755) + med * (fi - 2.5) * 0.42;
        float phaseVal = dot(pos, dir) * 3.14159265 + phason;
        float cVal = cos(phaseVal);
        float sVal = sin(phaseVal);
        sumCos += cVal;
        sumSin += sVal;
        float wF = max(fwidth(phaseVal), 0.002);
        dualGrid += 1.0 - smoothstep(0.0, wF * 0.85, abs(cVal));
    }

    float normCos = sumCos / 6.0;
    float normSin = sumSin / 6.0;
    float fwRidge = max(fwidth(normCos), 0.0015);
    float primaryRidge = 1.0 - smoothstep(0.0, fwRidge * 2.1, abs(normCos));
    float secondaryRidge = 1.0 - smoothstep(0.0, max(fwidth(normSin), 0.0015) * 1.8, abs(normSin - 0.18));
    float isoFilaments = quasiIsoContour(normCos * 0.7 + normSin * 0.3, 3.0, 1.05);

    float peakField = clamp(abs(normCos), 0.0, 1.0);
    float starNodes = pow(peakField, 6.5) * uNodeGain * (1.0 + 1.8 * high);
    float starHalo = exp(-12.0 * (1.0 - peakField)) * uNodeGain * (0.45 + 0.9 * high);

    vec3 meshCyan = vec3(0.08, 0.82, 1.0);
    vec3 meshViolet = vec3(0.55, 0.25, 0.98);
    vec3 nodeGold = vec3(1.0, 0.84, 0.45);
    vec3 col = vec3(0.0);

    float meshEnergy = (primaryRidge * 0.75 + secondaryRidge * 0.42 + isoFilaments * 0.55 + dualGrid * 0.09) * uGlow;
    col += mix(meshCyan, meshViolet, 0.5 + 0.5 * normSin) * meshEnergy;
    col += mix(nodeGold, vec3(0.95, 0.99, 1.0), peakField) * (starNodes + starHalo);
    col *= smoothstep(0.92, 0.32, length(uv));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
