/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric futuristic HUD chronograph dial rings framing a clean pitch-black center logo safe zone with DMX-style segmented chase.",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 96.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float dmxSegHash(float cellId, float ringId) {
    return fract(sin(cellId * 127.1 + ringId * 311.7) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
    float mid  = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
    float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.5);

    float t8 = TIME * (6.28318530718 / 8.0);
    float r = length(uv) / max(uScale, 0.1);
    float theta = atan(uv.y, uv.x + 1e-6);

    float safeGap = max(uCenterGap, 0.35);
    float rLocal = max(r - safeGap, 0.0);
    float bandScale = uRingCount * 2.15;
    float rScaled = rLocal * bandScale;

    float ringId = floor(rScaled);
    float ringF = abs(fract(rScaled) - 0.5);
    float fwR = max(fwidth(rScaled), 1e-4);

    float dirSign = (uDirection >= 0.0) ? 1.0 : -1.0;
    float counterDir = ((mod(ringId, 2.0) < 0.5) ? 1.0 : -1.0) * dirSign;

    float spin = TIME * uSpeed * 0.16 * counterDir + 0.08 * sin(t8) * counterDir;
    float angNorm = fract(theta / 6.28318530718 + spin);

    float segs = (mod(ringId, 3.0) < 1.0) ? uTickDensity : mix(8.0, 20.0, mod(ringId, 2.0));
    float segId = floor(angNorm * segs);
    float segF = 0.5 - abs(fract(angNorm * segs) - 0.5);
    float segHash = dmxSegHash(segId, ringId);

    float angFW = max(fwidth(cos(theta)) + fwidth(sin(theta)), 1e-4);
    float segMask = smoothstep(0.05, 0.05 + 1.5 * angFW * segs * 0.15, segF);
    float chase = pow(fract(segHash - TIME * uSpeed * 0.75 * counterDir + ringId * 0.19), 3.2);

    float arcLine = 1.0 - smoothstep(0.04, 0.04 + 1.8 * fwR, ringF);
    float arcHalo = exp(-ringF * 11.0) * 0.42;

    float tickLine = (1.0 - smoothstep(0.18, 0.18 + 1.8 * fwR, ringF)) * segMask;
    float bracket = step(0.45, fract(angNorm * 4.0 + mid * 0.25)) * (1.0 - smoothstep(0.12, 0.12 + 1.8 * fwR, ringF));

    float outerBound = safeGap + (uRingCount / bandScale) + 0.05;
    float zoneMask = smoothstep(safeGap, safeGap + 0.025, r) * (1.0 - smoothstep(outerBound - 0.04, outerBound + 0.03, r));

    vec3 silverCol = vec3(0.88, 0.94, 1.0);
    vec3 cyanCol   = vec3(0.16, 0.90, 1.0);
    vec3 sapphCol  = vec3(0.14, 0.36, 0.98);

    vec3 ringCol = mix(sapphCol, cyanCol, clamp(chase + bass * 0.9, 0.0, 1.0));
    vec3 col = ringCol * (arcLine * (0.65 + chase * 1.1) + arcHalo) * uGlow;
    col += silverCol * (tickLine * (0.55 + high * 1.7) + bracket * (0.35 + bass * 1.4)) * uGlow;
    col *= zoneMask;

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
