/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mach-Zehnder laser interferometer fringes framing a clean center logo safe zone with DMX optical bench rail chase [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

vec3 interferoPalette(float t) {
    vec3 a = vec3(0.32, 0.42, 0.58);
    vec3 b = vec3(0.38, 0.46, 0.42);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.55, 0.12, 0.02);
    return a + b * cos(6.2831853 * (c * t + d));
}

float sharpFringe(float phaseVal, float sharpness) {
    float wave = 0.5 + 0.5 * cos(phaseVal);
    float aa = max(fwidth(phaseVal) * 0.45, 0.015);
    float crest = pow(clamp(wave, 0.0, 1.0), sharpness);
    return smoothstep(aa, aa + 0.18, crest);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(audioBass * uAudioGain, 0.0, 1.0), 2.5);
    float mid = pow(clamp(audioMed * uAudioGain, 0.0, 1.0), 2.5);
    float high = pow(clamp(audioHigh * uAudioGain, 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float drive = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));
    float r = length(uv);
    float ang = atan(uv.y, uv.x);

    float safeGap = max(uCenterGap, 0.35);
    float centerMask = smoothstep(safeGap, safeGap + 0.09, r);
    float outerFade = smoothstep(0.95, 0.56, r);

    float tiltAngle = 0.42 * sin(tau) + mid * 0.65;
    vec2 beamDir = vec2(cos(tiltAngle), sin(tiltAngle));
    vec2 srcOffset = vec2(cos(drive), sin(drive)) * 0.06;
    float sphericalPath = length(uv - srcOffset);
    float planarPath = dot(uv, beamDir);

    float opdBase = (sphericalPath - planarPath) * uFringeDensity - drive * 2.0 - bass * 3.14159;
    float dispScale = (uDispersion + high * 0.35) * 0.085;

    float fR = sharpFringe(opdBase * (1.0 - dispScale), 5.5);
    float fG = sharpFringe(opdBase, 6.0);
    float fB = sharpFringe(opdBase * (1.0 + dispScale), 5.5);

    vec3 fringeCol = vec3(fR * 0.35 + fG * 0.15, fG * 0.85, fB * 1.15);
    fringeCol += interferoPalette(fract(opdBase * 0.08 + tau * 0.15)) * (fR + fG + fB) * 0.25;
    fringeCol *= centerMask * outerFade;

    float railInner = safeGap + 0.015;
    float railOuter = safeGap + 0.36;
    float dInner = abs(r - railInner);
    float dOuter = abs(r - railOuter);
    float railDist = min(dInner, dOuter);

    float cellCount = 48.0;
    float cellIndex = floor((ang + 3.14159265) / 6.2831853 * cellCount);
    float cellFract = fract((ang + 3.14159265) / 6.2831853 * cellCount) - 0.5;
    float cellHash = hash11(cellIndex + 13.7);
    float chase = pow(max(0.0, sin(cellHash * 6.2831853 + cellIndex * 0.2618 - drive * 2.0)), 6.0);
    float segMask = smoothstep(0.46, 0.28, abs(cellFract));

    float core = exp(-railDist * 130.0) * (0.45 + 1.1 * chase);
    float halo = exp(-railDist * 22.0) * (0.12 + 0.65 * chase) * uGlow;
    float fwRail = max(fwidth(railDist), 0.001);
    float razor = smoothstep(fwRail * 2.0, 0.0, railDist) * 0.55;

    vec3 railTone = mix(vec3(0.08, 0.52, 1.0), vec3(0.85, 0.96, 1.0), chase);
    vec3 railCol = railTone * (core + halo + razor) * segMask * (1.0 + bass * 0.75);

    vec3 col = fringeCol * (0.65 + uGlow * 0.75) + railCol;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
