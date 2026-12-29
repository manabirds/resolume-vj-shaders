/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Harmonic standing-wave strings on pitch-black background with dual-layer Z-parallax optical interference planes, 3-wavelength RGB chromatic dispersion, soft depth fog, and 3-band FFT reactivity.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uStrings", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.16 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float evalStringY(float xNorm, float mode, float omegaT, float amp) {
  float env = sin(PI * clamp(xNorm, 0.0, 1.0));
  return amp * env * sin(PI * mode * xNorm) * sin(omegaT);
}

vec3 evalLayerStrings(vec2 p, float zLayer, float tBase, float lowB, float midB, float highB) {
  float xNorm = p.x * 0.52 + 0.5;
  if (xNorm < 0.0 || xNorm > 1.0) {
    return vec3(0.0);
  }
  float countF = clamp(uStrings, 4.0, 16.0);
  float aa = max(fwidth(p.y), 0.0015);
  vec3 acc = vec3(0.0);
  float dispOffset = 0.0038 * (1.0 + 1.5 * zLayer);

  for (int i = 0; i < 16; i++) {
    if (float(i) < countF) {
      float fracIdx = (float(i) + 0.5) / countF;
      float yBase = mix(-0.42, 0.42, fracIdx);

      float lowW = 1.0 - smoothstep(0.0, 0.45, fracIdx);
      float highW = smoothstep(0.55, 1.0, fracIdx);
      float midW = max(0.0, 1.0 - lowW - highW);
      float bandDrive = lowW * lowB + midW * midB + highW * highB;

      float mode = floor(1.0 + fracIdx * max(uHarmonics, 1.0));
      float omegaT = tBase * (1.0 + 0.25 * float(i)) + zLayer * 0.9;
      float amp = uAmplitude * (0.45 + 1.35 * bandDrive) * (1.0 - 0.22 * zLayer);

      float yWaveR = yBase + evalStringY(xNorm - dispOffset, mode, omegaT, amp);
      float yWaveG = yBase + evalStringY(xNorm, mode, omegaT, amp);
      float yWaveB = yBase + evalStringY(xNorm + dispOffset, mode, omegaT, amp);

      float dR = abs(p.y - yWaveR);
      float dG = abs(p.y - yWaveG);
      float dB = abs(p.y - yWaveB);

      float coreR = smoothstep(0.0038 + aa, 0.0005, dR);
      float coreG = smoothstep(0.0038 + aa, 0.0005, dG);
      float coreB = smoothstep(0.0038 + aa, 0.0005, dB);

      float halo = exp(-dG * (55.0 - 22.0 * bandDrive)) * (0.28 + 0.55 * bandDrive);
      vec3 cyanTone = vec3(0.05, 0.92, 1.0);
      vec3 violetTone = vec3(0.62, 0.28, 1.0);
      vec3 baseTone = mix(cyanTone, violetTone, fracIdx);
      vec3 filament = vec3(coreR, coreG, coreB) * mix(baseTone, vec3(1.0), 0.55);

      acc += (filament + baseTone * halo) * smoothstep(0.0, 0.08, xNorm) * smoothstep(1.0, 0.92, xNorm);
    }
  }
  return acc;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float lowB = max(pow(clamp(audioBass, 0.0, 1.0), 2.5), pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  float midB = max(pow(clamp(audioMed, 0.0, 1.0), 2.5), pow(clamp(uAudioMid, 0.0, 1.0), 2.5));
  float highB = max(pow(clamp(audioHigh, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5));

  float loop8 = mod(TIME, 8.0) / 8.0;
  float tBase = loop8 * TAU * max(floor(uSpeed + 0.5), 1.0) + TIME * 0.1 * uSpeed;

  vec2 parallaxShift = vec2(0.03 * sin(loop8 * TAU), 0.018 * cos(loop8 * TAU));
  vec3 frontPlane = evalLayerStrings(uv, 0.0, tBase, lowB, midB, highB);
  vec3 backPlane = evalLayerStrings(uv * 1.18 + parallaxShift, 1.0, tBase * 0.5, lowB, midB, highB);

  float depthFog = exp(-0.85 * (1.0 + 0.5 * length(uv)));
  vec3 col = frontPlane + backPlane * 0.55 * depthFog;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
