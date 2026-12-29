/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Nested geometric diamond wireframe frames with multi-octave trigonometric domain warping, gradient-normalized iso-contour filaments, star corner flares, and center logo safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uAspectSkew", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.6, "MAX": 1.8 },
    { "NAME": "uFlareGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 domainWarpTrig(vec2 p, float tLoop, float mid) {
    const int OCTAVES = 3;
    vec2 w = p;
    float amp = 0.032 * (1.0 + 0.65 * mid);
    float freq = 3.2;
    for (int i = 0; i < OCTAVES; i++) {
        float fi = float(i);
        vec2 s = vec2(
            sin(w.y * freq + tLoop * (1.0 + fi)),
            cos(w.x * freq - tLoop * (1.0 + fi))
        );
        w += s * amp;
        amp *= 0.52;
        freq *= 1.85;
    }
    return w;
}

float starFlareNode(vec2 d, float radius, float sharpness) {
    float r = length(d);
    float crossArms = exp(-abs(d.x) * sharpness) * exp(-abs(d.y) * 9.0)
                    + exp(-abs(d.y) * sharpness) * exp(-abs(d.x) * 9.0);
    float core = exp(-r / max(radius, 0.01));
    return core + crossArms * 0.75 * exp(-r * 6.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float lowBeat = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    float midDrive = clamp(max(uAudioMid, audioMed), 0.0, 1.0);
    float highSpark = clamp(max(uAudioHigh, audioHigh), 0.0, 1.0);

    float loopT = TIME * 0.78539816 * uSpeed;
    float dirSign = uDirection >= 0.0 ? 1.0 : -1.0;

    vec2 absUv = abs(uv);
    float l1Raw = absUv.x + absUv.y * uAspectSkew;
    vec2 warped = domainWarpTrig(uv, loopT, midDrive);
    float l1Warped = abs(warped.x) + abs(warped.y) * uAspectSkew;
    float breathe = 0.025 * sin(loopT * 2.0 - l1Raw * 4.0);
    float l1Field = mix(l1Raw, l1Warped, 0.45) + breathe;

    float phaseScroll = l1Field * uScale - dirSign * loopT * 1.2732395;
    float ringWave = fract(phaseScroll) - 0.5;
    float ringGrad = max(fwidth(phaseScroll), 1e-4);
    float ringNorm = abs(ringWave) / ringGrad;
    float diamondFrames = smoothstep(1.9, 0.35, ringNorm) + 0.38 * exp(-ringNorm * 0.48);

    // Secondary iso-contour harmonic sub-frame
    float subWave = abs(sin(phaseScroll * 6.2831853 + 1.5707963));
    float subGrad = max(fwidth(phaseScroll * 6.2831853), 1e-4);
    float subFilament = smoothstep(1.7, 0.3, subWave / subGrad) * 0.45;

    // Crisp diagonal intersection rails
    float diagDiff = abs(absUv.x - absUv.y * uAspectSkew);
    float diagGrad = max(fwidth(diagDiff), 1e-4);
    float diagRail = smoothstep(2.0, 0.35, diagDiff / diagGrad) + 0.3 * exp(-diagDiff * 48.0);

    // Star-shaped corner flare nodes along cardinal axes
    float nodeR = uCenterGap + 0.22 + 0.08 * sin(loopT * 2.0);
    float flareH = starFlareNode(vec2(absUv.x - nodeR, absUv.y), 0.035 + 0.025 * lowBeat, 85.0);
    float flareV = starFlareNode(vec2(absUv.x, absUv.y - nodeR / max(uAspectSkew, 0.5)), 0.035 + 0.025 * lowBeat, 85.0);
    float flares = (flareH + flareV) * uFlareGain * (0.45 + 1.35 * lowBeat + 0.45 * highSpark);

    float safeMask = smoothstep(uCenterGap - 0.025, uCenterGap + 0.045, l1Raw);
    float outerMask = 1.0 - smoothstep(0.85, 1.32, l1Raw);

    vec3 colIce = vec3(0.92, 0.98, 1.00);
    vec3 colCyan = vec3(0.06, 0.88, 1.00);
    vec3 colMagenta = vec3(0.92, 0.22, 0.96);

    float hueBand = 0.5 + 0.5 * sin(phaseScroll * 3.1415926);
    vec3 frameCol = mix(colCyan, colMagenta, hueBand * 0.72);
    frameCol = mix(frameCol, colIce, smoothstep(0.65, 1.0, diamondFrames));

    vec3 col = (frameCol * (diamondFrames + subFilament) + mix(colCyan, colIce, 0.5) * diagRail * 0.55) * safeMask * outerMask;
    col += mix(colCyan, colIce, 0.75) * flares * safeMask;
    col *= (0.68 + uGlow * 0.92) * (1.0 + 0.5 * lowBeat);

    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
