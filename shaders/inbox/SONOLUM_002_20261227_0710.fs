/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Acoustic cavitation sonoluminescence chamber with collapsing pressure-wave shells, incandescent star-like plasma core flash, and bilateral stepped architectural framing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float hash21Sono(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float polarNoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash21Sono(i);
  float b = hash21Sono(i + vec2(1.0, 0.0));
  float c = hash21Sono(i + vec2(0.0, 1.0));
  float d = hash21Sono(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float plasmaTendrils(float r, float angle, float phase, float crackle) {
  const int OCT = 4;
  float sum = 0.0;
  float amp = 0.55;
  float freq = 3.0;
  for (int i = 0; i < OCT; i++) {
    vec2 np = vec2(cos(angle * freq + phase), sin(angle * freq - phase)) * (1.2 + r * 2.5) + float(i) * 3.7;
    float n = polarNoise(np * (1.0 + crackle * 0.5));
    sum += amp * (1.0 - abs(n * 2.0 - 1.0));
    freq *= 2.05;
    amp *= 0.52;
  }
  return pow(clamp(sum, 0.0, 1.0), 2.4);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = fract(TIME / 8.0);
  float loopPhase = 6.2831853 * loopT * max(floor(uSpeed * 2.0 + 0.5), 1.0);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  vec2 muv = vec2(abs(uv.x), uv.y);
  vec2 p = uv / max(uScale, 0.25);
  float r = length(p);
  float ang = atan(p.y, p.x);

  float collapseCycle = pow(0.5 + 0.5 * cos(loopPhase * 2.0), 3.0);
  float bubbleR = 0.28 - 0.11 * collapseCycle - 0.08 * bass;
  float bubbleWall = exp(-abs(r - bubbleR) * 28.0);
  float fresnelRim = pow(clamp(1.0 - abs(r - bubbleR) * 4.5, 0.0, 1.0), 3.0) * smoothstep(0.05, bubbleR, r);

  float waveArg = r * uShockFreq - loopPhase * 3.0 + med * 3.5;
  float shockR = pow(0.5 + 0.5 * sin(waveArg - 0.22), 4.0);
  float shockG = pow(0.5 + 0.5 * sin(waveArg), 4.0);
  float shockB = pow(0.5 + 0.5 * sin(waveArg + 0.24), 4.0);
  vec3 shockHalo = vec3(shockR * 0.45, shockG * 0.85, shockB * 1.15) * exp(-max(r - bubbleR, 0.0) * 2.4);

  float tendril = plasmaTendrils(r, ang, loopPhase, high);
  float coreFlash = exp(-r * (14.0 - 5.0 * collapseCycle - 3.5 * bass)) * (1.2 + collapseCycle * 1.6 + bass);
  float starRays = exp(-abs(sin(ang * 4.0 + loopPhase * 0.5)) * 12.0) * exp(-r * 6.0);

  float archTier = floor(muv.x * 6.0) / 6.0;
  float archMetric = max(muv.x, abs(muv.y) * 0.8 + 0.15 * archTier);
  float archMask = smoothstep(0.32, 0.72, archMetric);
  float archRib = exp(-abs(archMetric - 0.12 * floor(archMetric * 8.0 + 0.5)) * 36.0) * archMask;
  float sweepY = fract(loopT * 2.0 + archTier * 0.2) * 1.6 - 0.8;
  float edgeSweep = exp(-abs(muv.y - sweepY) * 16.0) * smoothstep(0.36, 0.68, muv.x);

  vec3 chamberBg = mix(vec3(0.015, 0.025, 0.065), vec3(0.04, 0.08, 0.18), exp(-r * 1.8));
  vec3 plasmaCol = mix(vec3(0.22, 0.58, 1.0), vec3(1.0, 0.92, 0.78), clamp(coreFlash * 0.75, 0.0, 1.0));
  vec3 archCol = mix(vec3(0.1, 0.75, 1.0), vec3(0.65, 0.25, 1.0), 0.5 + 0.5 * sin(archTier * 6.2831 + loopPhase));

  vec3 col = chamberBg;
  col += shockHalo * (0.45 + 0.55 * uGlow);
  col += vec3(0.2, 0.72, 1.0) * (bubbleWall * 1.1 + fresnelRim * 0.55);
  col += plasmaCol * (coreFlash + starRays * 0.7 + tendril * exp(-r * 2.8) * (0.8 + high * 1.4)) * uPlasmaGain;
  col += archCol * (archRib * 0.55 + edgeSweep * 0.95) * (0.6 + 0.6 * uGlow);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
