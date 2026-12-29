/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mach-Zehnder optical interferometer fringes framing a clean center logo safe zone with bilateral stepped geometric arches and vertical edge-sweep pulses.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float archStepProfile(vec2 muv, float gap) {
  float tier = floor(muv.x * 7.0) / 7.0;
  float archMetric = max(muv.x, abs(muv.y) * 0.82 + 0.14 * tier);
  return archMetric - gap;
}

float fringeWave(float opd, float sharpness) {
  float wave = 0.5 + 0.5 * cos(opd);
  float aa = max(fwidth(opd), 0.002);
  float crest = pow(clamp(wave, 0.0, 1.0), sharpness);
  return smoothstep(0.08, 0.92, crest * (1.0 / (1.0 + aa * 0.15)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPhase = 6.2831853 * fract(TIME / 8.0) * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  vec2 muv = vec2(abs(uv.x), uv.y);
  float safeGap = max(uCenterGap, 0.35);
  float archDist = archStepProfile(muv, safeGap);
  float frameMask = smoothstep(0.0, 0.11, archDist);

  float tilt = 0.35 * sin(loopPhase) + 0.45 * med;
  vec2 beamDir = normalize(vec2(cos(tilt), sin(tilt)));
  float rSph = length(vec2(muv.x - 0.18, muv.y * 0.92));
  float planarPath = dot(muv, beamDir);
  float baseOpd = (rSph * 1.15 - planarPath * 0.85) * uFringeDensity + loopPhase * 2.0 + bass * 4.5;

  float dispSpan = (uDispersion + high * 0.45) * 0.14;
  float fR = fringeWave(baseOpd * (1.0 - dispSpan), 5.5);
  float fG = fringeWave(baseOpd, 6.0);
  float fB = fringeWave(baseOpd * (1.0 + dispSpan * 1.15), 6.5);

  float stepTier = floor(muv.x * 8.0);
  float stepRib = abs(fract(muv.x * 8.0) - 0.5);
  float archLine = exp(-abs(archDist - 0.08 * floor(archDist * 10.0 + 0.5)) * 42.0);
  float archBevel = smoothstep(0.06, 0.0, stepRib) * smoothstep(0.0, 0.06, archDist);

  float sweepPos = fract(TIME / 8.0 * (1.0 + floor(uSpeed + 0.5)) + stepTier * 0.125) * 1.8 - 0.9;
  float edgeRail = smoothstep(safeGap + 0.12, safeGap + 0.45, muv.x);
  float vertSweep = exp(-abs(muv.y - sweepPos) * 14.0) * edgeRail;
  float counterSweep = exp(-abs(muv.y + sweepPos * 0.85) * 16.0) * edgeRail;

  vec3 laserCyan = vec3(0.08, 0.88, 1.0);
  vec3 laserSapphire = vec3(0.18, 0.42, 1.0);
  vec3 laserGold = vec3(1.0, 0.72, 0.22);
  vec3 fringeCol = vec3(fR, fG, fB) * mix(laserSapphire, laserCyan, 0.65 + 0.35 * sin(baseOpd * 0.15));
  fringeCol += vec3(0.95, 0.98, 1.0) * pow(fG, 3.0) * 0.45;

  vec3 archCol = mix(laserCyan, laserGold, 0.5 + 0.5 * sin(stepTier * 1.3 + loopPhase));
  vec3 pulseCol = mix(laserSapphire, vec3(1.0, 0.35, 0.82), 0.5 + 0.5 * high) * (vertSweep + counterSweep * 0.8);

  vec3 col = (fringeCol * (0.65 + 0.75 * uGlow) + archCol * (archLine * 0.7 + archBevel * 0.35) + pulseCol * (0.8 + 0.6 * uGlow)) * frameMask;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
