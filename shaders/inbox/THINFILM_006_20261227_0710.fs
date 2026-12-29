/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hyperbolic circle-inversion folded optical thin-film interference ribbons with RGB wavelength dispersion and center safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uRibbonWarp", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 thinFilmSpectrum(float pathDiff) {
  vec3 wavelengths = vec3(0.0, 0.3333, 0.6667);
  return 0.5 + 0.5 * cos(6.28318530718 * (pathDiff + wavelengths));
}

vec2 hyperbolicFold(vec2 p, float ph) {
  float r2 = max(dot(p, p), 1e-4);
  vec2 inv = p / r2;
  float blend = 0.48 + 0.14 * sin(ph);
  return mix(p, inv * 0.42, blend);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float drift = TIME * uSpeed * 0.78539816339;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  vec2 geoP = hyperbolicFold(uv, loopPhase);
  float ribbonAccum = 0.0;
  vec3 spectrumAccum = vec3(0.0);

  const int RIBBONS = 4;
  for (int i = 0; i < RIBBONS; i++) {
    float fi = float(i);
    float phaseOffset = loopPhase * (1.0 + fi * 0.25) + drift * 0.5 + med * 1.4;
    float waveY = 0.22 * sin(geoP.x * (2.6 + fi * 0.7) * uRibbonWarp + phaseOffset)
                + 0.09 * cos(geoP.x * 5.2 - phaseOffset * 1.5);
    float curveDist = abs(geoP.y - (fi - 1.5) * 0.28 - waveY * (1.0 + 0.25 * bass));
    float thickness = 0.065 + 0.025 * sin(geoP.x * 3.0 + loopPhase);
    float aa = max(fwidth(curveDist), 1e-4);
    float core = smoothstep(thickness + aa, max(thickness * 0.15 - aa, 0.0), curveDist);
    float fresnelRim = pow(1.0 - clamp(curveDist / max(thickness, 1e-4), 0.0, 1.0), 2.2);

    float pathDiff = uFilmThickness * (1.0 - curveDist * 4.5 + 0.35 * sin(geoP.x * 4.0 + loopPhase)) + fi * 0.22;
    vec3 irid = thinFilmSpectrum(pathDiff);
    float shimmer = 1.0 + high * 1.2 * (0.5 + 0.5 * sin(geoP.x * 18.0 - loopPhase * 3.0));

    spectrumAccum += irid * (core * 0.55 + fresnelRim * 0.95) * shimmer;
    ribbonAccum += core;
  }

  float safeGap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(safeGap, safeGap + 0.08, length(uv));
  float horizFade = smoothstep(1.05, 0.52, abs(uv.x));
  float outerFade = smoothstep(1.08, 0.65, length(uv));

  vec3 col = spectrumAccum * (0.45 + 0.55 * clamp(ribbonAccum, 0.0, 1.0)) * centerMask * horizFade * outerFade * uGlow;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
