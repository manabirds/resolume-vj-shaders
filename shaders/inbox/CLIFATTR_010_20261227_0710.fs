/*{"ISFVSN":"2.0","DESCRIPTION":"[Layer3 / Blend: Add or Screen] Analytical Clifford and De Jong strange attractor density filaments with segmented DMX orbital rail pixel chase and multi-layer core halo bloom","INPUTS":[{"NAME":"uSpeed","TYPE":"float","DEFAULT":0.5,"MIN":0.0,"MAX":2.5},{"NAME":"uScale","TYPE":"float","DEFAULT":1.8,"MIN":0.6,"MAX":3.5},{"NAME":"uParamA","TYPE":"float","DEFAULT":1.7,"MIN":-2.5,"MAX":2.5},{"NAME":"uParamB","TYPE":"float","DEFAULT":1.5,"MIN":-2.5,"MAX":2.5},{"NAME":"uGlow","TYPE":"float","DEFAULT":0.9,"MIN":0.0,"MAX":1.5},{"NAME":"uAudioGain","TYPE":"float","DEFAULT":0.75,"MIN":0.0,"MAX":2.0}]}*/
float cliffDmxHash(vec2 cell) {
    vec3 p3 = fract(vec3(cell.xyx) * vec3(0.1031, 0.1030, 0.0973));
    p3 += dot(p3, p3.yzx + 33.33);
    return fract((p3.x + p3.y) * p3.z);
}

mat2 cliffRot(float ang) {
    float c = cos(ang);
    float s = sin(ang);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tau8 = TIME * 0.78539816339;
    float morphWave = sin(tau8);
    float animT = TIME * uSpeed;

    vec2 p = cliffRot(animT * 0.392699 + med * 0.85) * (uv * uScale);
    float a = uParamA + 0.22 * sin(tau8 + animT * 0.5);
    float b = uParamB + 0.22 * cos(tau8 - animT * 0.4);
    float c = 0.72 + 0.35 * sin(tau8 * 2.0 + 1.1) + 0.25 * bass;
    float d = 0.86 + 0.32 * cos(tau8 * 2.0 + 0.4);

    const int ITER = 14;
    float minTrap = 1e4;
    float accumDensity = 0.0;
    float dmxAccum = 0.0;
    float causticSpark = 0.0;

    for (int i = 0; i < ITER; i++) {
        float fi = float(i);
        p = vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));

        float rOrb = length(p);
        float trapLine = abs(rOrb - (0.75 + 0.35 * morphWave));
        float fwTrap = max(fwidth(trapLine), 0.0025);
        float filament = 1.0 - smoothstep(0.0, fwTrap * 2.4, trapLine);

        float orbAng = atan(p.y, p.x);
        float segCell = floor(orbAng * 3.8197186 + 12.0);
        float cellRand = cliffDmxHash(vec2(segCell, fi));
        float chasePhase = fract(segCell * 0.083333 - animT * 1.0 + cellRand * 0.35);
        float dmxPacket = smoothstep(0.65, 0.92, chasePhase) * (0.4 + 0.6 * step(0.25, cellRand));

        float coreLayer = exp(-trapLine * 44.0);
        float haloLayer = exp(-trapLine * 8.5);
        float weight = exp(-fi * 0.11);

        minTrap = min(minTrap, trapLine);
        accumDensity += (filament * 0.45 + coreLayer * 0.9 + haloLayer * 0.28) * weight;
        dmxAccum += dmxPacket * (coreLayer + haloLayer * 0.45) * weight;
        causticSpark += pow(clamp(1.0 - trapLine * 3.2, 0.0, 1.0), 4.0) * weight * high;
    }

    vec3 col = vec3(0.0);
    vec3 deepCyan = vec3(0.06, 0.78, 1.0);
    vec3 magentaCore = vec3(1.0, 0.22, 0.76);
    vec3 goldSpark = vec3(1.0, 0.86, 0.42);

    float surge = uGlow * (0.55 + 1.25 * bass);
    col += mix(deepCyan, magentaCore, clamp(minTrap * 1.6, 0.0, 1.0)) * accumDensity * 0.36 * surge;
    col += mix(vec3(0.88, 0.98, 1.0), goldSpark, 0.5) * dmxAccum * (0.65 + 0.8 * bass);
    col += vec3(0.95, 0.98, 1.0) * causticSpark * 0.85;
    col *= smoothstep(1.05, 0.35, length(uv));

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
