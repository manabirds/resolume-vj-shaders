/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Analytic magnetic dipole flux lines with multi-octave trigonometric domain warping, traveling charge pulses, and gradient-normalized contours.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uPoleDist", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.15, "MAX": 0.95 },
    { "NAME": "uFieldDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 28.0 },
    { "NAME": "uPulseRate", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 4.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 trigDomainWarp(vec2 p, float t, float breathe) {
  const int OCTAVES = 3;
  vec2 w = p;
  float amp = 0.045 * (1.0 + 0.55 * breathe);
  float freq = 2.6;
  for (int i = 0; i < OCTAVES; i++) {
    vec2 shift = vec2(sin(w.y * freq + t), sin(w.x * freq - t));
    w += shift * amp;
    amp *= 0.55;
    freq *= 1.85;
  }
  return w;
}

vec3 dipoleCosinePalette(float t) {
  vec3 a = vec3(0.24, 0.42, 0.85);
  vec3 b = vec3(0.32, 0.45, 0.42);
  vec3 c = vec3(1.00, 1.00, 1.00);
  vec3 d = vec3(0.45, 0.25, 0.72);
  return a + b * cos(6.28318530718 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float kick = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float mid = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.2);
  float high = pow(clamp(max(audioHigh, uAudioHigh), 0.0, 1.0), 2.2);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  float breathe = 0.5 + 0.5 * sin(t * 2.0) + mid * 0.6;
  vec2 p = trigDomainWarp(uv * uScale, t, breathe);

  float poleX = uPoleDist * (1.0 + 0.1 * sin(t));
  vec2 d1 = p - vec2(-poleX, 0.0);
  vec2 d2 = p - vec2(poleX, 0.0);
  float r1 = max(length(d1), 0.015);
  float r2 = max(length(d2), 0.015);

  float psi = (p.x + poleX) / r1 - (p.x - poleX) / r2;
  float phi = log(r1 / r2);

  float scaledPsi = psi * uFieldDensity;
  float isoDist = abs(fract(scaledPsi + 0.5) - 0.5);
  float fw = max(fwidth(scaledPsi), 1e-4);
  float fluxLine = smoothstep(0.08 + fw * 1.35, 0.0, isoDist);
  float fluxHalo = exp(-isoDist / max(fw * 1.6, 0.028));

  float pulsePhase = mod(phi * 0.55 - TIME * uPulseRate + fract(psi * 2.0) * 0.35, 1.0);
  float pulse = pow(smoothstep(0.22, 0.0, abs(pulsePhase - 0.5)), 2.2) * (0.45 + 1.15 * kick);
  float poleGlow = (exp(-r1 * 9.0) + exp(-r2 * 9.0)) * (0.55 + 0.85 * kick);

  vec3 baseCol = dipoleCosinePalette(clamp(abs(psi) * 0.32 + 0.12 * sin(t), 0.0, 1.0));
  vec3 col = baseCol * (fluxLine * 1.15 + fluxHalo * 0.55) * (0.65 + 0.65 * uGlow);
  col += vec3(0.68, 0.98, 1.0) * (fluxLine * pulse * 1.45 + poleGlow);
  col += vec3(0.55, 0.32, 1.0) * fluxHalo * (0.25 + 0.65 * high);

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  alpha = mix(1.0, alpha, clamp(uAlphaMode, 0.0, 1.0));
  gl_FragColor = vec4(col, alpha);
}
