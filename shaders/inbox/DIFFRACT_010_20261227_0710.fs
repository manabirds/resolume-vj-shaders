/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference with 3-wavelength RGB spectral dispersion, logarithmic spiral symmetry, and beat ripples.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.40 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.5, "MAX": 16.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.20, "MIN": 0.0, "MAX": 0.65 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float evalDiffractionChannel(vec2 p, float r, float theta, float logR, float lambdaOffset, float tAnim, float slits, float sharpness, float rippleShift) {
    float dispPhase = lambdaOffset * uDispersion;
    float crossX = exp(-abs(p.x - dispPhase * 0.05) * (28.0 + sharpness * 4.5));
    float crossY = exp(-abs(p.y + dispPhase * 0.05) * (28.0 + sharpness * 4.5));
    float crosshair = (crossX + crossY) * exp(-r * 1.45);

    float orderSum = 0.0;
    const int ORDERS = 5;
    for (int m = 1; m <= ORDERS; m++) {
        float fm = float(m);
        float angWave = cos(theta * slits + dispPhase * fm * 3.2 + sin(tAnim) * 0.4);
        float spike = pow(max(0.0, angWave), sharpness + fm * 1.4);
        float dashRing = 0.5 + 0.5 * cos(r * (14.0 + fm * 5.0) - tAnim * 2.0 - rippleShift - dispPhase * 6.5);
        orderSum += spike * dashRing * exp(-r * (1.2 + fm * 0.35)) / fm;
    }

    float spiralArms = floor(max(slits * 0.5, 1.0));
    float spiralCW = pow(max(0.0, cos(theta * spiralArms + logR * 3.6 - tAnim + dispPhase * 4.5)), sharpness * 0.85);
    float spiralCCW = pow(max(0.0, cos(theta * spiralArms - logR * 3.6 + tAnim + dispPhase * 4.5)), sharpness * 0.85);
    float beatRipple = 0.5 + 0.5 * cos(r * 22.0 - tAnim * 2.0 - rippleShift);
    float spiralInterf = (spiralCW + spiralCCW) * beatRipple * smoothstep(0.04, 0.22, r) * exp(-r * 1.65);

    return crosshair * 0.95 + orderSum * 1.25 + spiralInterf * 0.85;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float lowBand = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midBand = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);
    float highBand = pow(clamp(max(uAudioHigh, audioHigh), 0.0, 1.0), 2.5);

    float loop8 = mod(TIME, 8.0) * 0.78539816339;
    float speedMul = max(1.0, floor(uSpeed * 2.0 + 0.5));
    float tAnim = loop8 * speedMul;

    vec2 p = uv / max(uScale, 0.25);
    float r = length(p);
    float theta = atan(p.y, p.x) + midBand * 0.35;
    float logR = log(max(r, 1e-4));

    float slits = floor(uSlits + 0.5);
    float rippleShift = lowBand * 4.5;

    float chR = evalDiffractionChannel(p, r, theta, logR, -1.0, tAnim, slits, uBeamSharpness, rippleShift);
    float chG = evalDiffractionChannel(p, r, theta, logR,  0.0, tAnim, slits, uBeamSharpness, rippleShift);
    float chB = evalDiffractionChannel(p, r, theta, logR,  1.0, tAnim, slits, uBeamSharpness, rippleShift);

    vec3 specRaw = vec3(chR, chG, chB);
    vec3 prismPalette = vec3(0.08, 0.92, 1.0) * chG + vec3(1.0, 0.22, 0.78) * chR * 0.72 + vec3(0.18, 1.0, 0.56) * chB * 0.65;
    vec3 goldAccent = vec3(1.0, 0.84, 0.25) * pow(max(0.0, chR * chG), 1.4) * (0.35 + highBand * 1.1);

    float centerMask = mix(1.0, smoothstep(0.06, 0.36, length(uv)), clamp(uCenterDim, 0.0, 1.0));
    vec3 col = (specRaw * 0.55 + prismPalette * 0.75 + goldAccent) * uGlow * (1.0 + lowBand * 0.95 + highBand * 0.45) * centerMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    if (!uAlphaMode) {
        alpha = 1.0;
    }

    gl_FragColor = vec4(col, alpha);
}
