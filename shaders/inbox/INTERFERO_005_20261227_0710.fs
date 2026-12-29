/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mach-Zehnder optical interferometer phase-shift fringes with hex-lattice folding and center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;

float hash21(vec2 p) {
    p = fract(p * vec2(127.1, 311.7));
    p += dot(p, p + 19.19);
    return fract(p.x * p.y);
}

vec2 hexCellPhase(vec2 p, float scale, out float edgeDist, out float sparsity) {
    vec2 q = p * scale;
    vec2 r = vec2(1.0, 1.7320508);
    vec2 h = r * 0.5;
    vec2 a = mod(q, r) - h;
    vec2 b = mod(q - h, r) - h;
    vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
    vec2 id = floor((q - gv) / h + 0.5);
    edgeDist = 0.5 - max(abs(gv.x), dot(abs(gv), normalize(r)));
    sparsity = step(0.35, hash21(id));
    return gv;
}

float fringeChannel(vec2 p, float kScale, float phaseShift, float tiltAngle, float cellJitter) {
    float rSph = length(p);
    vec2 dir = vec2(cos(tiltAngle), sin(tiltAngle));
    float planar = dot(p, dir);
    float opd = (rSph - planar) * kScale + phaseShift + cellJitter;
    float wave = 0.5 + 0.5 * cos(opd);
    float aa = max(fwidth(opd), 0.02);
    float crest = pow(wave, 3.2) * smoothstep(1.2, 0.15, aa * 0.12);
    return crest;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float safeGap = clamp(uCenterGap, 0.35, 0.78);
    float rad = length(uv);
    float centerMask = smoothstep(safeGap - 0.02, safeGap + 0.07, rad);

    float cyc = TIME * (TAU / 8.0);
    float phaseShift = cyc * (1.0 + floor(uSpeed * 2.0 + 0.5)) + bass * 3.8;
    float tilt = 0.45 + 0.35 * sin(cyc) + mid * 0.85;
    float disp = uDispersion * (0.12 + high * 0.22);

    float edgeD = 0.0;
    float sparse = 0.0;
    vec2 hexUv = hexCellPhase(uv, 5.2, edgeD, sparse);
    float cellJitter = sparse * 0.45 * sin(length(hexUv) * 12.0 - cyc);

    float diagWave = 0.5 + 0.5 * sin((uv.x + uv.y) * 6.5 - cyc * 2.0);
    float kR = uFringeDensity * (1.0 - disp);
    float kG = uFringeDensity;
    float kB = uFringeDensity * (1.0 + disp);

    float iR = fringeChannel(uv, kR, phaseShift, tilt, cellJitter);
    float iG = fringeChannel(uv, kG, phaseShift + 0.2, tilt + 0.04 * disp, cellJitter);
    float iB = fringeChannel(uv, kB, phaseShift + 0.4, tilt + 0.08 * disp, cellJitter);

    vec3 fringeCol = vec3(iR, iG, iB);
    vec3 spectralTint = mix(vec3(0.12, 0.78, 1.0), vec3(0.98, 0.28, 0.78), diagWave);
    vec3 col = fringeCol * spectralTint * (0.85 + uGlow * 0.65);

    float aaEdge = max(fwidth(edgeD), 0.004);
    float latticeRim = smoothstep(0.03 + aaEdge, 0.001, abs(edgeD - 0.02)) * sparse * diagWave;
    col += mix(vec3(0.25, 0.95, 0.85), vec3(1.0, 0.75, 0.35), high) * latticeRim * (0.45 + high * 0.8);

    float outerFade = smoothstep(1.15, 0.55, rad);
    col *= centerMask * outerFade;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
