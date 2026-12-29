/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 12-fold dodecagonal quasicrystal interference mesh with diffraction lattice nodes and bilateral stepped architectural arch framing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uPhasonShift", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uNodeGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME / 8.0);
  float loopPhase = 6.2831853 * loopT * max(floor(uSpeed * 2.0 + 0.5), 1.0);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  vec2 muv = vec2(abs(uv.x), uv.y);
  float breathScale = uScale * (1.0 + 0.14 * sin(loopPhase) + 0.18 * bass);
  vec2 p = muv * breathScale;

  const int N_WAVES = 6;
  float waveSum = 0.0;
  float dualSum = 0.0;
  float phason = uPhasonShift + med * 1.4;

  for (int i = 0; i < N_WAVES; i++) {
    float fi = float(i);
    float ang = fi * 0.52359877;
    vec2 dir = vec2(cos(ang), sin(ang));
    float arg = dot(p, dir) + loopPhase + phason * cos(fi * 1.0471975);
    waveSum += cos(arg);
    dualSum += sin(arg * 1.6180339);
  }

  float aa1 = max(fwidth(waveSum), 0.004);
  float aa2 = max(fwidth(dualSum), 0.004);
  float meshLine = smoothstep(1.85, 0.0, abs(waveSum) / aa1);
  float dualLine = smoothstep(1.65, 0.0, abs(dualSum) / aa2) * 0.65;

  float peakNorm = clamp(abs(waveSum) / 6.0, 0.0, 1.0);
  float diffNode = pow(peakNorm, 8.0) * (1.0 + 1.4 * high) * uNodeGain;

  float archTier = floor(muv.x * 7.0) / 7.0;
  float archMetric = max(muv.x, abs(muv.y) * 0.84 + 0.12 * archTier);
  float archGate = smoothstep(0.18, 0.36, archMetric);
  float archRib = exp(-abs(archMetric - 0.11 * floor(archMetric * 9.0 + 0.5)) * 42.0) * archGate;
  float sweepY = fract(loopT * 2.0 + archTier * 0.16) * 1.8 - 0.9;
  float edgeSweep = exp(-abs(muv.y - sweepY) * 16.0) * smoothstep(0.32, 0.65, muv.x);

  vec3 goldTone = vec3(1.0, 0.72, 0.22);
  vec3 cyanTone = vec3(0.08, 0.86, 1.0);
  vec3 violetTone = vec3(0.62, 0.28, 1.0);

  vec3 col = mix(cyanTone, goldTone, 0.5 + 0.5 * sin(waveSum * 0.4 + loopPhase)) * meshLine * (0.75 + 0.75 * uGlow);
  col += mix(violetTone, cyanTone, 0.6) * dualLine * (0.55 + 0.55 * uGlow);
  col += vec3(1.0, 0.96, 0.88) * diffNode * 1.8;
  col += mix(cyanTone, goldTone, 0.5) * (archRib * 0.6 + edgeSweep * 0.95) * archGate;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
