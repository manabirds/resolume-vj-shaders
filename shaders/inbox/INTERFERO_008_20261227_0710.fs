/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mach-Zehnder optical interferometer phase-shift fringes with N-fold kaleidoscopic sector folding and dark center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSectorFolds", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2(float a) {
    float c = cos(a);
    float s = sin(a);
    return mat2(c, -s, s, c);
}

vec2 kaleidoFold(vec2 p, float folds, float spin) {
    float r = length(p);
    float ang = atan(p.y, p.x + 1e-6) + spin;
    float sector = TAU / max(folds, 3.0);
    ang = mod(ang, sector);
    ang = abs(ang - 0.5 * sector);
    return r * vec2(cos(ang), sin(ang));
}

vec3 fringePalette(float t, float hi) {
    vec3 c1 = vec3(0.05, 0.95, 0.88);
    vec3 c2 = vec3(0.18, 0.45, 1.00);
    vec3 c3 = vec3(0.88, 0.22, 0.96);
    vec3 base = mix(c1, c2, smoothstep(0.0, 0.55, t));
    return mix(base, c3, smoothstep(0.45, 1.0, t) * (0.65 + 0.35 * hi));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float mid  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float tLoop = TIME * (TAU / 8.0) * uSpeed;
    float r = length(uv);

    // Enforce dark center logo safe zone (uCenterGap >= 0.35)
    float gap = max(uCenterGap, 0.35);
    float safeMask = smoothstep(gap, gap + 0.085, r);
    float rimGuide = exp(-abs(r - gap - 0.025) * 48.0) * (0.45 + 0.7 * bass);

    float folds = floor(uSectorFolds + 0.5);
    vec2 p = kaleidoFold(uv, folds, tLoop * 0.25);

    // Coherent spherical & tilted planar Mach-Zehnder wavefronts
    vec2 srcA = vec2(0.48 + 0.08 * cos(tLoop), 0.16 * sin(tLoop * 2.0));
    vec2 srcB = vec2(-0.32, 0.24 * cos(tLoop));
    float tiltAngle = 0.45 + 0.35 * sin(tLoop) + 0.65 * mid;
    vec2 beamDir = vec2(cos(tiltAngle), sin(tiltAngle));

    float pathSpherical = length(p - srcA) - 0.35 * length(p - srcB);
    float pathPlanar = dot(p, beamDir);
    float opdBase = (pathSpherical - pathPlanar) * uFringeDensity + tLoop * 2.0 + bass * 4.2;

    float disp = uDispersion * (0.55 + 0.9 * high);
    vec3 lambdaScale = vec3(1.0 - 0.16 * disp, 1.0, 1.0 + 0.22 * disp);

    vec3 col = vec3(0.0);
    const int N_HARMONICS = 3;
    for (int i = 0; i < N_HARMONICS; i++) {
        float fi = float(i);
        float w = 1.0 / (1.0 + fi * 0.85);
        vec3 phaseRGB = opdBase * lambdaScale * (1.0 + 0.5 * fi) + fi * 0.9;
        vec3 fw = max(fwidth(phaseRGB), vec3(0.001));

        // Sharpen constructive crests; keep destructive troughs pitch black
        vec3 wave = 0.5 + 0.5 * cos(phaseRGB);
        vec3 crest = pow(clamp(wave, 0.0, 1.0), vec3(7.0));
        vec3 aaFilter = smoothstep(0.0, 1.0, 1.0 - fw * 0.18);
        vec3 fringe = crest * aaFilter * w;

        vec3 tone = fringePalette(fract(p.x * 0.7 + fi * 0.31 + 0.1 * sin(tLoop)), high);
        col += fringe * tone;
    }

    // Add crisp interference bezel ring hugging the safe zone perimeter
    vec2 rotP = rot2(tLoop * 0.5) * p;
    float bezelRipple = pow(clamp(0.5 + 0.5 * cos(rotP.x * uFringeDensity * 0.5 - tLoop * 3.0), 0.0, 1.0), 4.0);
    col += rimGuide * mix(vec3(0.1, 0.85, 1.0), vec3(0.95, 0.35, 0.95), bezelRipple);

    col *= safeMask * (0.75 + uGlow * 1.15);
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
