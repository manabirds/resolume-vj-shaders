/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Floating optical thin-film interference ribbons evaluating RGB path-difference wavelengths for breakdown transparency.",
  "CREDIT": "vj-workspace auto patch Batch 22",
  "ISFVSN": "2.0",
  "CATEGORIES": ["THINFILM", "ABSTRACT", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define TAU 6.28318530718

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col, float floorLow, float floorHigh) {
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  return smoothstep(floorLow, floorHigh, lum);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * TAU);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec3 thinFilmSpectrum(float pathDiff) {
  return 0.5 + 0.5 * cos(TAU * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;

  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 1.0), 2.0) * uAudioGain;

  float drift = t + midEnv * 0.45;
  vec3 accum = vec3(0.0);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float yOff = (fi - 1.5) * 0.26;
    float amp = (0.14 + 0.04 * bassEnv) * (1.0 - fi * 0.08);
    float wave = amp * sin(uv.x * (2.6 + fi * 0.55) + drift * (1.1 + fi * 0.24) + fi * 1.4);
    float ripple = 0.018 * (0.4 + highEnv) * sin(uv.x * 11.0 - drift * 2.8 + fi * 2.1);

    float d = abs(uv.y - (yOff + wave + ripple));
    float bandWidth = 0.085 + 0.02 * sin(uv.x * 3.0 + drift + fi);
    float fresnel = pow(clamp(d / max(bandWidth, 0.01), 0.0, 1.0), 1.6);
    float ribbonBody = exp(-pow(d / max(bandWidth * 0.65, 0.01), 2.0));
    float edgeLine = 1.0 - smoothstep(0.0, max(fwidth(d), 0.002) * 3.0, abs(d - bandWidth * 0.55));

    float pathDiff = uFilmThickness * (0.45 + 1.15 * fresnel + 0.25 * sin(uv.x * 2.2 - drift * 0.7 + fi));
    vec3 irid = thinFilmSpectrum(pathDiff);
    accum += irid * (ribbonBody * 0.52 + edgeLine * 0.85) * uGlow;
  }

  float hFade = smoothstep(1.05, 0.55, abs(uv.x));
  float vFade = smoothstep(0.95, 0.65, abs(uv.y));
  float edgeMask = hFade * vFade;

  vec3 col = acesApprox(accum * edgeMask);
  float alpha = layer3Alpha(col, 0.02, 0.08) * edgeMask;
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
