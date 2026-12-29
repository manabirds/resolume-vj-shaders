/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-layer Z-parallax crystal optical caustics with iterative domain warping and 3-wavelength RGB chromatic dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float crystalCausticEval(vec2 p, float ph, float warpAmt, float glowExp) {
  const int OCTAVES = 4;
  for (int i = 0; i < OCTAVES; i++) {
    float fi = float(i + 1);
    p += (warpAmt / fi) * vec2(
      sin(p.y * fi * 1.35 + ph * (1.0 + 0.25 * fi)),
      cos(p.x * fi * 1.25 - ph * (0.8 + 0.2 * fi))
    );
  }
  float d = sin(p.x * 1.8 + sin(p.y * 1.6 + ph)) + cos(p.y * 1.7 + cos(p.x * 1.5 - ph));
  float falloff = pow(1.0 / (abs(d) + 0.01), glowExp) * 0.018;
  float facetEdge = smoothstep(2.0, 0.2, abs(d) / max(fwidth(d), 1e-4)) * 0.18;
  return falloff + facetEdge;
}

vec3 crystalDisperse(vec2 p, float ph, float warpAmt, float glowExp, float disp) {
  vec2 offset = vec2(disp, disp * 0.65);
  float r = crystalCausticEval(p + offset, ph, warpAmt, glowExp);
  float g = crystalCausticEval(p, ph, warpAmt, glowExp);
  float b = crystalCausticEval(p - offset, ph, warpAmt, glowExp);
  return vec3(r, g, b);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float t = TIME * uSpeed * 0.78539816339;

  float kick = max(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.2);
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0);

  float warpDyn = uWarp * (1.0 + 0.45 * kick + 0.15 * sin(loopPhase));
  float dispDyn = uDispersion * (1.0 + high * 1.1);

  vec2 nearP = (uv * 0.85 + vec2(0.08 * cos(loopPhase), 0.06 * sin(loopPhase))) * uScale;
  vec3 nearRGB = crystalDisperse(nearP, loopPhase + t * 0.35, warpDyn, uGlow, dispDyn);

  vec2 farP = (uv * 1.55 - vec2(0.12 * sin(loopPhase), 0.09 * cos(loopPhase)) + vec2(med * 0.25)) * uScale;
  vec3 farRGB = crystalDisperse(farP, -loopPhase + t * 0.2, warpDyn * 0.85, uGlow * 0.9, dispDyn * 1.3);

  vec3 fogCol = mix(vec3(0.015, 0.035, 0.085), vec3(0.04, 0.12, 0.24), smoothstep(-0.6, 0.6, uv.y));
  float fogMix = smoothstep(0.15, 1.1, length(uv)) * 0.45;

  vec3 nearTint = vec3(0.55, 0.92, 1.0) * nearRGB * (1.0 + kick * 1.5);
  vec3 farTint = vec3(0.35, 0.55, 0.98) * farRGB * 0.65;
  vec3 col = mix(fogCol + nearTint + farTint, fogCol * 1.1, fogMix);

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
