/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "INTERFERO [Layer3 / Blend: Add or Screen] - Mach-Zehnder laser interferometer phase-shift fringes framing a clean center logo safe zone with trig-warped iso-contour filaments and RGB dispersion.",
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

vec2 interferoDomainWarp(vec2 p, float phase) {
    vec2 w = p;
    float amp = 0.036;
    for (int i = 0; i < 3; i++) {
        float freq = 3.6 * pow(1.8, float(i));
        float ph = phase * float(i + 1);
        w += amp * vec2(
            sin(w.y * freq + ph) + 0.5 * cos(w.x * freq * 0.6 - ph),
            cos(w.x * freq - ph) + 0.5 * sin(w.y * freq * 0.6 + ph)
        );
        amp *= 0.5;
    }
    return w;
}

float opticalPathDiff(vec2 p, float phase, float tiltAngle, float breath) {
    vec2 w = interferoDomainWarp(p, phase);
    vec2 beamDir = vec2(cos(tiltAngle), sin(tiltAngle));
    float planarWave = dot(w, beamDir);
    vec2 srcOffset = 0.14 * vec2(cos(phase), sin(phase));
    float sphericalWave = length(w - srcOffset) * breath;
    return sphericalWave - planarWave * 0.72;
}

float evalFringeChannel(float opd, float density, float shift, float aaWidth) {
    float wave = 0.5 + 0.5 * cos(opd * density + shift);
    float sharpened = pow(clamp(wave, 0.0, 1.0), 6.0);
    float crisp = smoothstep(0.18 + aaWidth * 4.0, 0.92, wave);
    return mix(sharpened, crisp, 0.35);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t8 = fract(TIME / 8.0);
    float tau8 = t8 * TAU;

    float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
    float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
    float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

    float breath = 1.0 + 0.065 * sin(tau8 * 2.0);
    float phaseAnim = tau8 * max(0.25, uSpeed);
    float tiltAngle = 0.785398 + 0.55 * sin(tau8) + med * 0.85;
    float pathShift = tau8 * 2.0 + bass * 3.8;

    float opd = opticalPathDiff(uv, phaseAnim, tiltAngle, breath);
    float eps = 0.0025;
    float opdX = opticalPathDiff(uv + vec2(eps, 0.0), phaseAnim, tiltAngle, breath);
    float opdY = opticalPathDiff(uv + vec2(0.0, eps), phaseAnim, tiltAngle, breath);
    vec2 opdGrad = vec2(opdX - opd, opdY - opd) / eps;
    float gradMag = max(length(opdGrad), 0.0001);

    float aa = max(fwidth(opd * uFringeDensity) * 0.04, 0.005);
    float disp = (uDispersion + 0.35 * high) * 0.16;

    float fR = evalFringeChannel(opd, uFringeDensity * (1.0 - disp), pathShift, aa);
    float fG = evalFringeChannel(opd, uFringeDensity, pathShift, aa);
    float fB = evalFringeChannel(opd, uFringeDensity * (1.0 + disp), pathShift, aa);

    vec3 fringeRaw = vec3(fR, fG, fB);
    vec3 laserCyan = vec3(0.08, 0.92, 1.0);
    vec3 laserViolet = vec3(0.62, 0.28, 1.0);
    vec3 laserAmber = vec3(1.0, 0.45, 0.22);

    vec3 col = fringeRaw.g * laserCyan * 0.95
             + fringeRaw.b * laserViolet * 0.65
             + fringeRaw.r * laserAmber * (0.45 + 0.4 * uDispersion);

    float isoVal = sin(opd * uFringeDensity * 0.25 + pathShift * 0.25);
    float isoDist = abs(isoVal) / (gradMag * uFringeDensity * 0.25);
    float isoFilament = exp(-isoDist * 26.0) * (0.45 + 0.65 * high);
    col += mix(laserCyan, vec3(0.95, 0.98, 1.0), 0.5) * isoFilament * uGlow * 0.65;

    float safeGap = max(uCenterGap, 0.35);
    float r = length(uv);
    float centerMask = smoothstep(safeGap * 0.85, safeGap + 0.15, r);
    float rimAccent = exp(-abs(r - (safeGap + 0.08)) * 32.0) * (0.25 + 0.45 * bass) * uGlow;
    col = col * centerMask + laserCyan * rimAccent * centerMask;
    col *= (0.7 + 0.6 * uGlow);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
