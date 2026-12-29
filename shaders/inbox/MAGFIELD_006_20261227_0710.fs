/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Symmetrical magnetic dipole flux lines with dual-layer Z-parallax interference planes, 3-wavelength RGB dispersion, and charge pulses [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.32, "MIN": 0.1, "MAX": 0.65 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 14.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec3 dipolePalette(float t) {
    vec3 a = vec3(0.18, 0.42, 0.68);
    vec3 b = vec3(0.28, 0.38, 0.44);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.62, 0.32, 0.12);
    return a + b * cos(6.2831853 * (c * t + d));
}

vec3 evalDipolePlane(vec2 p, float poleD, float dens, float pulseRate, float tau, float bass, float mid, float high, float zFog) {
    vec2 pA = vec2(-poleD, 0.0);
    vec2 pB = vec2(poleD, 0.0);
    vec2 dA = p - pA;
    vec2 dB = p - pB;

    float psi = atan(dA.y, dA.x) - atan(dB.y, dB.x);
    float rA2 = max(dot(dA, dA), 1e-4);
    float rB2 = max(dot(dB, dB), 1e-4);
    float phi = 0.5 * log(rA2 / rB2);

    float disp = 0.028 + high * 0.035;
    float sR = abs(fract(psi * dens * (1.0 - disp) / 6.2831853) - 0.5);
    float sG = abs(fract(psi * dens / 6.2831853) - 0.5);
    float sB = abs(fract(psi * dens * (1.0 + disp) / 6.2831853) - 0.5);

    float fw = max(fwidth(psi * dens / 6.2831853), 0.012);
    vec3 arcLine = vec3(
        smoothstep(fw * 1.8, 0.0, sR),
        smoothstep(fw * 1.8, 0.0, sG),
        smoothstep(fw * 1.8, 0.0, sB)
    );

    float pulseArg = phi * 1.35 - TIME * pulseRate * (0.5 + uSpeed) - tau;
    float chargePacket = pow(0.5 + 0.5 * cos(pulseArg * 3.14159265), 10.0);
    float beatBoost = 0.65 + 1.45 * bass;

    float poleGlow = exp(-sqrt(rA2) * 16.0) + exp(-sqrt(rB2) * 16.0);
    float arcHalo = exp(-sG * 14.0) * 0.35 * uGlow;

    vec3 baseCol = dipolePalette(psi * 0.25 + mid * 0.4 + tau * 0.08);
    vec3 planeCol = baseCol * arcLine * (0.75 + uGlow * 0.55) + baseCol * arcHalo;
    planeCol += vec3(0.85, 0.98, 1.0) * chargePacket * arcLine.g * beatBoost;
    planeCol += vec3(0.45, 0.85, 1.0) * poleGlow * (0.45 + 0.7 * bass);
    return planeCol * zFog;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.25);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float poleD = uPoleDist * (1.0 + 0.08 * sin(tau));

    vec3 frontPlane = evalDipolePlane(p, poleD, uFieldDensity, uPulseRate, tau, bass, mid, high, 1.0);

    vec2 parallaxShift = vec2(cos(tau), sin(tau)) * 0.035;
    vec2 pRear = (p + parallaxShift) * 1.24;
    float rearFog = exp(-0.68 - length(pRear) * 0.55);
    vec3 rearPlane = evalDipolePlane(pRear, poleD * 1.08, uFieldDensity * 0.85, uPulseRate * 0.75, -tau, bass, mid, high, rearFog);

    float outerFade = smoothstep(0.92, 0.5, length(uv));
    vec3 col = (frontPlane + rearPlane * 0.65) * outerFade;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
