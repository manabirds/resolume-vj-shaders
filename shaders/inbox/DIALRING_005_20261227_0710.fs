/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Concentric HUD chronograph dial rings and radial degree ticks with polar log-spiral interference and center safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv / max(uScale, 0.3);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float tau = TIME * 0.78539816339;
    float dir = uDirection >= 0.0 ? 1.0 : -1.0;
    float rotSpeed = tau * (1.0 + floor(uSpeed * 2.0 + 0.5)) * dir;

    float r = length(p);
    float theta = atan(p.y, p.x);

    float safeGap = max(uCenterGap, 0.35);
    float ringSpan = max(0.55 - safeGap, 0.12);
    float rNorm = (r - safeGap) / ringSpan;
    float inDial = smoothstep(0.0, 0.04, rNorm) * smoothstep(1.06, 0.96, rNorm);

    float ringCoord = rNorm * uRingCount;
    float ringIdx = floor(ringCoord);
    float dRing = abs(fract(ringCoord) - 0.5);
    float fwRing = max(fwidth(ringCoord), 0.008);
    float ringLine = smoothstep(fwRing * 1.9, 0.0, dRing);

    float ringParity = mod(ringIdx, 2.0) * 2.0 - 1.0;
    float ringAng = theta + rotSpeed * ringParity * (0.35 + 0.12 * ringIdx);
    float arcGate = step(0.18, sin(ringAng * (2.0 + mod(ringIdx, 3.0)) + hash11(ringIdx) * 6.28));
    float arcSweep = pow(0.5 + 0.5 * cos(ringAng - rotSpeed * 2.0), 6.0) * (0.5 + 1.2 * bass);

    float tickGrid = fract(ringAng * uTickDensity / 6.2831853) - 0.5;
    float fwTick = max(fwidth(tickGrid), 0.01);
    float tickLine = smoothstep(fwTick * 1.8, 0.0, abs(tickGrid)) * step(0.68, fract(ringCoord));

    float logR = log(max(r, 1e-4));
    float spA = sin(logR * 12.0 + theta * 4.0 - rotSpeed * 2.0);
    float spB = sin(logR * 12.0 - theta * 4.0 + rotSpeed * 2.0);
    float spiralInterf = pow(clamp(0.5 + 0.5 * (spA * spB), 0.0, 1.0), 4.0);
    float beatRipple = 0.5 + 0.5 * sin(r * 28.0 - bass * 4.0 - tau * 4.0 * dir);

    vec3 silver = vec3(0.88, 0.94, 1.0);
    vec3 electricCyan = vec3(0.12, 0.86, 1.0);
    vec3 deepSapphire = vec3(0.08, 0.28, 0.95);

    vec3 dialCol = mix(deepSapphire, electricCyan, spiralInterf + 0.35 * mid) * (ringLine * arcGate + tickLine * 0.65);
    dialCol += silver * (ringLine * arcSweep + exp(-dRing * 18.0) * 0.22 * uGlow * beatRipple);
    dialCol += electricCyan * spiralInterf * beatRipple * (0.35 + 0.85 * high) * uGlow;
    dialCol *= inDial;

    vec3 col = dialCol;
    col = (1.0 - exp(-col * 1.3));

    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
