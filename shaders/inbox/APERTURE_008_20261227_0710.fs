/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Precision kaleidoscopic optical iris shutter blades and radial ticks framing a clean center logo safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.78 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 48.0, "MIN": 12.0, "MAX": 96.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.3);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float spin = tau * (1.0 + floor(uSpeed * 2.0 + 0.5));

    float nBlades = max(3.0, floor(uBlades + 0.5));
    float sector = 6.28318530718 / nBlades;

    float r = length(p);
    float ang = atan(p.y, p.x) + spin * 0.25;
    float sectorAng = mod(ang + sector * 0.5, sector) - sector * 0.5;
    float kaleidoAng = abs(sectorAng);

    float openR = max(uOpenAmount, 0.35) + 0.055 * sin(tau * 2.0) + 0.08 * bass;
    openR = clamp(openR, 0.35, 0.82);

    float bladeTilt = 0.52 + 0.14 * sin(tau) + mid * 0.18;
    vec2 bladeN = vec2(cos(bladeTilt), sin(bladeTilt));
    vec2 fp = vec2(cos(sectorAng), sin(sectorAng)) * r;
    vec2 kp = vec2(cos(kaleidoAng), sin(kaleidoAng)) * r;

    float dBlade = abs(dot(fp, bladeN) - openR);
    float dStrut = abs(dot(kp, vec2(bladeN.x, -bladeN.y)) - (openR + 0.065));

    float fwBlade = max(fwidth(dBlade), 0.0015);
    float fwStrut = max(fwidth(dStrut), 0.0015);
    float bladeEdge = smoothstep(fwBlade * 2.2, 0.0, dBlade);
    float strutEdge = smoothstep(fwStrut * 2.0, 0.0, dStrut);

    float bladeGlow = exp(-dBlade * 38.0) * 0.5 * uGlow;
    float housingMask = smoothstep(openR - 0.008, openR + 0.012, r) * smoothstep(0.56, 0.44, r);

    float tickGrid = fract((atan(p.y, p.x) - spin * 0.15) * uTickDensity / 6.2831853) - 0.5;
    float fwTick = max(fwidth(tickGrid), 0.01);
    float tickLine = smoothstep(fwTick * 1.8, 0.0, abs(tickGrid));
    float tickBand = smoothstep(0.41, 0.42, r) * smoothstep(0.475, 0.465, r);
    float outerRing = smoothstep(0.006, 0.0, abs(r - 0.48)) + exp(-abs(r - 0.48) * 45.0) * 0.35 * uGlow;

    float safeCut = smoothstep(openR - 0.01, openR + 0.015, r);

    vec3 iceBlue = vec3(0.28, 0.82, 1.0);
    vec3 sapphire = vec3(0.12, 0.35, 0.98);
    vec3 coolWhite = vec3(0.92, 0.97, 1.0);

    vec3 col = mix(sapphire, iceBlue, bladeEdge) * (bladeEdge + bladeGlow) * housingMask;
    col += coolWhite * (bladeEdge * 0.55 + strutEdge * 0.45) * housingMask * (1.0 + bass * 0.8);
    col += mix(iceBlue, coolWhite, high) * tickLine * tickBand * (0.65 + high * 0.9);
    col += iceBlue * outerRing * 0.65;
    col *= safeCut;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
