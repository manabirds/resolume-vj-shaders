/*{"ISFVSN":"2.0","DESCRIPTION":"Kinetic 3D Miura-ori tessellated origami wall with analytical facet normals, multi-octave trigonometric domain warp, iso-contour filaments, and neon crease edges","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.55,"MIN":0.0,"MAX":2.5},{"NAME":"uCellScale","TYPE":"float","DEFAULT":5.5,"MIN":2.0,"MAX":14.0},{"NAME":"uFoldDepth","TYPE":"float","DEFAULT":0.75,"MIN":0.1,"MAX":1.5},{"NAME":"uCreaseGlow","TYPE":"float","DEFAULT":0.85,"MIN":0.0,"MAX":1.5},{"NAME":"uAudioGain","TYPE":"float","DEFAULT":0.75,"MIN":0.0,"MAX":2.0}]}*/
mat2 rotOrigami(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

vec2 warpMiuraDomain(vec2 p, float t, float breath) {
    vec2 w = p;
    float amp = 0.045 * (0.65 + 0.35 * breath);
    for (int oct = 0; oct < 3; oct++) {
        float fo = float(oct);
        float freq = 1.6 + fo * 1.45;
        vec2 rp = rotOrigami(0.618 * fo) * w;
        w += amp * vec2(sin(rp.y * freq + t * (0.5 + 0.25 * fo)), cos(rp.x * freq - t * (0.4 + 0.2 * fo)));
        amp *= 0.48;
    }
    return w;
}

float isoContourLine(float fieldVal, float freq, float thickness) {
    float scaled = fieldVal * freq;
    float distWave = abs(fract(scaled + 0.5) - 0.5);
    float gradLen = max(length(vec2(dFdx(scaled), dFdy(scaled))), 0.0005);
    float pxDist = distWave / gradLen;
    return 1.0 - smoothstep(thickness * 0.4, thickness * 1.8, pxDist);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tau8 = TIME * 0.78539816339;
    float breath = 0.5 + 0.5 * sin(tau8);
    float animT = TIME * uSpeed;

    vec2 q = warpMiuraDomain(uv, tau8, breath) * uCellScale;
    float qy = q.y;
    float zigzag = abs(fract(qy * 0.5) * 2.0 - 1.0) - 0.5;
    float zigSlope = step(0.5, fract(qy * 0.5)) * 2.0 - 1.0;
    float skewAmp = 0.42 * (1.0 + 0.28 * breath + 0.35 * bass);
    float qx = q.x + skewAmp * zigzag;

    float ix = floor(qx);
    float iy = floor(qy);
    vec2 f = vec2(fract(qx) - 0.5, fract(qy) - 0.5);

    float foldPhase = ix * 0.52 - animT * 1.5707963 + iy * 0.31;
    float foldWave = 0.65 + 0.35 * sin(foldPhase);
    float tiltMag = uFoldDepth * (0.75 + 0.55 * foldWave + 0.9 * bass);

    float sx = step(0.0, f.x) * 2.0 - 1.0;
    float sy = step(0.0, f.y) * 2.0 - 1.0;
    float parity = mod(ix + iy, 2.0) * 2.0 - 1.0;

    vec3 facetNormal = normalize(vec3(
        sx * tiltMag * 0.85 + zigSlope * 0.18 * parity,
        sy * tiltMag * 0.72 * parity,
        1.0
    ));

    float lightOrbit = tau8 + animT * 0.6 + med * 1.8;
    vec3 keyLight = normalize(vec3(cos(lightOrbit) * 0.78, sin(lightOrbit * 0.5) * 0.55 + 0.25, 0.75));
    vec3 rimLight = normalize(vec3(-sin(lightOrbit) * 0.65, -0.45, 0.55));
    vec3 viewDir = vec3(0.0, 0.0, 1.0);
    vec3 halfVec = normalize(keyLight + viewDir);

    float diffKey = max(dot(facetNormal, keyLight), 0.0);
    float diffRim = max(dot(facetNormal, rimLight), 0.0);
    float spec = pow(max(dot(facetNormal, halfVec), 0.0), 28.0 + 18.0 * med);
    float fresnel = pow(1.0 - max(dot(facetNormal, viewDir), 0.0), 2.5);

    float grain = 0.92 + 0.08 * sin((f.x * 42.0 + f.y * 14.0) * sx);
    vec3 baseMetal = mix(vec3(0.04, 0.055, 0.08), vec3(0.11, 0.14, 0.19), 0.5 + 0.5 * parity);
    vec3 keyTone = mix(vec3(0.95, 0.58, 0.25), vec3(0.35, 0.85, 1.0), 0.5 + 0.5 * sin(lightOrbit * 0.5));
    vec3 rimTone = vec3(0.16, 0.45, 0.92);

    vec3 col = baseMetal * grain * (0.28 + 0.85 * diffKey)
             + keyTone * spec * (0.65 + 0.8 * med)
             + rimTone * (0.35 * diffRim + 0.45 * fresnel);

    float isoField = sin(qx * 0.75) * cos(qy * 0.75) + 0.35 * foldWave;
    float isoFilament = isoContourLine(isoField, 2.2, 1.15);
    col += vec3(0.18, 0.65, 0.95) * isoFilament * (0.18 + 0.35 * med);

    float dxInner = abs(f.x);
    float dxOuter = 0.5 - abs(f.x);
    float dyInner = abs(f.y);
    float dyOuter = 0.5 - abs(f.y);
    float fwX = max(fwidth(qx), 0.001);
    float fwY = max(fwidth(qy), 0.001);

    float mountainCrease = 1.0 - smoothstep(0.0, fwX * 1.9, min(dxInner, dxOuter));
    float valleyCrease = 1.0 - smoothstep(0.0, fwY * 1.9, min(dyInner, dyOuter));
    float creaseHalo = exp(-min(dxInner, dxOuter) * 26.0) + exp(-min(dyInner, dyOuter) * 26.0);

    float pulseEnergy = uCreaseGlow * (0.65 + 0.35 * sin(foldPhase * 2.0) + 1.45 * high);
    vec3 mountainCol = mix(vec3(0.12, 0.92, 1.0), vec3(0.85, 0.98, 1.0), mountainCrease);
    vec3 valleyCol = mix(vec3(0.95, 0.32, 0.78), vec3(1.0, 0.78, 0.32), 0.5 + 0.5 * parity);

    col += mountainCol * (mountainCrease * 0.95 + creaseHalo * 0.25) * pulseEnergy;
    col += valleyCol * (valleyCrease * 0.85 + creaseHalo * 0.18) * pulseEnergy;

    col = (1.0 - exp(-col * 1.3));
    float alpha = 1.0;
    gl_FragColor = vec4(col, alpha);
}
