/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Circular polariscope isochromatic stress fringe rings framing the outer viewport while keeping the center strictly dark and transparent.",
  "CREDIT": "vj-workspace auto patch Batch 24",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PHOTOELAS", "GEOMETRIC", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 }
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 0.8), 2.0) * uAudioGain;

  float t = TIME * uSpeed + 0.35 * midEnv;
  float r = length(uv);
  float safeGap = max(uCenterGap, 0.35);

  vec2 stress = vec2(0.0);
  const int NUM_LOADS = 4;
  for (int i = 0; i < NUM_LOADS; i++) {
    float ang = float(i) * (TAU * 0.25) + t * 0.45;
    vec2 loadPos = vec2(cos(ang), sin(ang)) * (0.72 + 0.05 * sin(t * 0.9 + float(i)));
    vec2 d = uv - loadPos;
    float r2 = max(dot(d, d), 0.015);
    float theta = atan(d.y, d.x);
    stress += vec2(cos(2.0 * theta), sin(2.0 * theta)) / r2;
  }

  float stressDiff = length(stress) * 0.095;
  float N = stressDiff * uFringeFreq * (1.0 + 0.15 * bassEnv);
  vec3 birefringence = 0.5 + 0.5 * cos(N * vec3(1.0, 1.15, 1.32) - t * 1.4);

  float aa = max(fwidth(N), 0.04);
  float fringeLine = pow(max(0.0, 1.0 - abs(fract(N * 0.5) - 0.5) * 2.0), 1.4);
  fringeLine = smoothstep(0.08, 0.85 + aa * 0.1, fringeLine);

  vec3 cCyan = vec3(0.04, 0.84, 0.96);
  vec3 cViolet = vec3(0.55, 0.26, 0.95);
  vec3 cMagenta = vec3(0.95, 0.24, 0.72);
  vec3 cGold = vec3(0.96, 0.78, 0.42);

  vec3 tint = mix(mix(cCyan, cViolet, birefringence.g), mix(cMagenta, cGold, birefringence.b), birefringence.r);
  vec3 accum = tint * birefringence * (0.45 + 0.85 * fringeLine) * uGlow * (0.85 + 0.35 * bassEnv + 0.25 * highEnv);

  float centerMask = smoothstep(safeGap * 0.92, safeGap + 0.08, r);
  float outerMask = 1.0 - smoothstep(0.90, 1.08, r);
  vec3 col = acesApprox(accum * centerMask * outerMask);

  float alpha = layer3Alpha(col, 0.02, 0.08) * centerMask;
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
