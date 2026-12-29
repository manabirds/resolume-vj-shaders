/*{
  "DESCRIPTION": "EQUALIZER_002 - Full-bleed 360-degree radial circular festival spectrum analyzer v3 with orbiting peak-hold dots and harmonic shockwave rings",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["EQUALIZER", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uBars", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 72.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorLow", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorMid", "TYPE": "color", "DEFAULT": [0.88, 0.16, 1.0, 1.0] },
    { "NAME": "uColorPeak", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.28, 1.0] }
  ]
}*/

float specRadial(float idxNorm, float t, float aL, float aH) {
  float sym = abs(idxNorm * 2.0 - 1.0);
  float bass = (1.0 - sym) * (0.28 + 0.52 * aL);
  float mid = 0.5 + 0.5 * sin(t * 4.4 - sym * 11.0 + cos(t * 2.1 + idxNorm * 12.56));
  float hi = 0.5 + 0.5 * sin(t * 8.2 + idxNorm * 25.13);
  return clamp(0.08 + 0.24 * mid + 0.16 * bass + 0.12 * hi * (0.35 + 0.65 * aH), 0.06, 0.48);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float barCount = max(floor(uBars + 0.5), 24.0);

  // Slow continuous rotation of the circular analyzer
  float rotA = ang + t * 0.22;
  float angNorm = fract(rotA / 6.2831853 + 0.5);
  float bScaled = angNorm * barCount;
  float barIdx = floor(bScaled);
  float barFrac = fract(bScaled) - 0.5;
  float idxNorm = barIdx / barCount;

  // Base radius leaves clean room for a center DJ logo while staying luminous
  float baseR = 0.25 + 0.025 * sin(t * 2.8) * uAudioLow;
  float amp = specRadial(idxNorm, t, uAudioLow, uAudioHigh);
  float peakAmp = max(amp, specRadial(idxNorm, t - 0.24, uAudioLow, uAudioHigh) * 0.98) + 0.035;

  // Angular wedge bar mask + inner/outer crisp SDF edges
  float barWidth = 1.0 - smoothstep(0.24, 0.36, abs(barFrac));
  float barGlowW = exp(-abs(barFrac) * 6.5);
  float rDist = r - baseR;
  float barMask = smoothstep(-0.01, 0.008, rDist) * (1.0 - smoothstep(amp - 0.015, amp + 0.012, rDist));

  // Crisp glowing floating peak-hold caps
  float dPeak = abs(rDist - peakAmp);
  float peakDot = exp(-dPeak * 68.0) * barWidth;
  float peakHalo = exp(-dPeak * 18.0) * 0.38 * barGlowW;

  // Inner glowing bass ring + outward subtle harmonic echo ring
  float baseRing = exp(-abs(r - baseR) * 62.0) + exp(-abs(r - baseR) * 14.0) * 0.38;
  float echoR = fract(t * 0.42) * 0.55 + baseR;
  float echoRing = exp(-abs(r - echoR) * 28.0) * (1.0 - smoothstep(0.45, 0.85, echoR)) * 0.55;

  // Radial heat color (cyan -> magenta -> white-gold peaks)
  float hMix = clamp(rDist / 0.42, 0.0, 1.0);
  vec3 barCol = mix(uColorLow.rgb, uColorMid.rgb, smoothstep(0.08, 0.68, hMix));
  barCol = mix(barCol, uColorPeak.rgb, smoothstep(0.65, 0.98, hMix));

  vec3 col = vec3(0.0);
  col += barCol * (barWidth * barMask * 1.25 + barGlowW * barMask * 0.45);
  col += mix(uColorPeak.rgb, vec3(1.0), 0.52) * (peakDot * 1.45 + peakHalo) * (0.85 + 0.55 * uAudioHigh);
  col += mix(uColorLow.rgb, vec3(1.0), 0.45) * (baseRing * (1.05 + 0.55 * uAudioLow) + echoRing);

  // Outer ambient radial rays so 16:9 edges stay lively
  float outerRay = exp(-abs(barFrac) * 12.0) * smoothstep(baseR + 0.05, 0.95, r) * 0.14 * (0.5 + 0.5 * sin(r * 10.0 - t * 4.0 + barIdx));
  col += mix(uColorMid.rgb, uColorLow.rgb, 0.5) * outerRay;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
