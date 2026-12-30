/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Weightless translucent optical ribbons twist through sparse darkness, calculating exact RGB wavelength path-difference interference to shimmer with shifting iridescent fringes along every curve.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { return smoothstep(floorLow, floorHigh, max(col.r, max(col.g, col.b))); }
float shapedFft(float rawFft, float timeVal, float freqHz) { return clamp(max(rawFft, 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853)), 0.0, 1.0); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;

  float bass = shapedFft(audioBass, TIME, 0.5) * uAudioGain;
  float med = shapedFft(audioMed, TIME, 1.0) * uAudioGain;
  float high = shapedFft(audioHigh, TIME, 2.0) * uAudioGain;

  vec3 accumColor = vec3(0.0);
  const int RIBBONS = 4;
  for (int i = 0; i < RIBBONS; i++) {
    float fi = float(i);
    float phaseOff = fi * 1.570796;
    // Smooth looping curved ribbon path
    float yCurve = sin(uv.x * 2.8 + t + phaseOff) * (0.28 + fi * 0.05 + bass * 0.08)
                 + cos(uv.x * 4.5 - t * 0.5 + phaseOff * 0.7) * (0.09 + high * 0.04);
    float distRibbon = abs(uv.y - yCurve);
    float thickness = (0.04 + 0.02 * sin(uv.x * 3.0 + t + fi)) * uFilmThickness;

    // Fresnel incident angle approximation
    float dSlope = cos(uv.x * 2.8 + t + phaseOff) * 2.8 * (0.28 + fi * 0.05);
    float cosIncidence = 1.0 / sqrt(1.0 + dSlope * dSlope);
    float pathDiff = (distRibbon / max(thickness, 0.001) + (1.0 - cosIncidence) * 1.5 + fi * 0.35 + med * 0.4);

    vec3 spectral = thinFilmSpectrum(pathDiff);
    float ribbonAlpha = smoothstep(thickness, 0.0, distRibbon);
    float edgeGlint = exp(-abs(distRibbon - thickness) * 55.0) * 1.5;

    accumColor += (spectral * ribbonAlpha * 0.9 + edgeGlint * vec3(0.9, 0.95, 1.0)) * uGlow;
  }

  // Suppress center void for logo protection
  float centerMask = smoothstep(0.2, 0.55, length(uv));
  accumColor *= centerMask;
  // Edge vignette fade
  accumColor *= smoothstep(1.3, 0.9, length(uv));

  accumColor = acesApprox(accumColor);
  float alpha = layer3Alpha(accumColor, 0.02, 0.08);
  gl_FragColor = vec4(accumColor, alpha);
}
