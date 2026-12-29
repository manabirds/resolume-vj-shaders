/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Single-pass analytical spirograph epitrochoid/hypotrochoid halo with thin-film glow and center logo safe zone.",
  "CREDIT": "vj-workspace auto patch Batch 21",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SPIROGRAPH", "GEOMETRIC", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.75 },
    { "NAME": "uHarmonicRatio", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 11.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define TAU 6.28318530718

vec3 acesApprox(vec3 x) {
  const float a = 2.51;
  const float b = 0.03;
  const float c = 2.43;
  const float d = 0.59;
  const float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(vec3 col, float floorLow, float floorHigh) {
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  return smoothstep(floorLow, floorHigh, lum);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * TAU);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec3 thinFilmPalette(float phase) {
  return 0.5 + 0.5 * cos(TAU * (phase + vec3(0.0, 0.28, 0.58)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;

  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 1.0), 2.0) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float breath = 1.0 + 0.04 * bassEnv * sin(t * 2.0);
  float baseR = (safeGap + 0.22) * uScale * breath;
  float lobeAmp = 0.11 * uScale;
  float kRatio = floor(uHarmonicRatio + 0.5);

  vec3 accum = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float phaseDrift = t * (0.6 + fi * 0.22) + midEnv * (0.35 + fi * 0.1);
    float rCurveA = baseR + lobeAmp * cos(kRatio * theta + phaseDrift + fi * 0.75);
    float rCurveB = baseR + lobeAmp * 0.65 * sin((kRatio + 2.0) * theta - phaseDrift * 0.85);
    float dA = abs(r - rCurveA);
    float dB = abs(r - rCurveB);
    float d = min(dA, dB);

    float aa = max(fwidth(d), 0.0015);
    float lineMask = 1.0 - smoothstep(0.0, aa * (2.2 + highEnv * 1.4), d);
    float halo = exp(-d * (28.0 - fi * 3.0)) * 0.28 * uGlow;

    vec3 tint = thinFilmPalette(fi * 0.21 + theta / TAU + t * 0.08);
    accum += tint * (lineMask * 1.1 + halo);
  }

  // Enforce clean center logo safe zone and outer edge fade
  float centerMask = smoothstep(safeGap * 0.92, safeGap + 0.06, r);
  float outerMask = 1.0 - smoothstep(0.88, 1.05, r);
  vec3 col = acesApprox(accum * centerMask * outerMask);

  float alpha = layer3Alpha(col, 0.02, 0.09) * centerMask;
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
