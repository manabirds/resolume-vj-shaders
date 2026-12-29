/*{
  "DESCRIPTION": "[Layer4 / Main Visual] Single-pass 5-fold aperiodic Penrose quasicrystal lattice carved from obsidian glass with cyan, indigo, and champagne gold ridges (L4 Full-Frame)",
  "CREDIT": "vj-workspace auto patch Batch 23",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PENROSE", "GEOMETRIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define TAU 6.28318530718

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * TAU);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

float penroseWaves(vec2 p, float t, out float ridgeMin) {
  float sumW = 0.0;
  ridgeMin = 10.0;
  for (int i = 0; i < 5; i++) {
    float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25); // 2*PI/5
    vec2 dir = vec2(cos(ang), sin(ang));
    float w = cos(dot(p, dir) * 3.14159265 + t * 0.6 * (mod(float(i), 2.0) * 2.0 - 1.0));
    sumW += w;
    ridgeMin = min(ridgeMin, abs(w));
  }
  return sumW;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;

  float t = TIME * uSpeed + 0.35 * midEnv;
  vec2 p = uv * uScale * (1.0 - 0.05 * bassEnv);

  float ridgeMin = 10.0;
  float sumW = penroseWaves(p, t, ridgeMin);

  float aa = max(fwidth(sumW), 0.03);
  float primaryEdge = 1.0 - smoothstep(0.0, aa * 2.2, abs(fract(sumW * 0.5 + 0.5) - 0.5) * 2.0);
  float fineEdge = exp(-ridgeMin * 16.0);
  float cellShade = 0.5 + 0.5 * sin(sumW * 1.8 - t);

  vec3 bg = vec3(0.02, 0.027, 0.071);
  vec3 cCyan = vec3(0.024, 0.714, 0.831);
  vec3 cIndigo = vec3(0.310, 0.275, 0.898);
  vec3 cGold = vec3(0.961, 0.769, 0.412);

  vec3 edgeCol = mix(mix(cIndigo, cCyan, cellShade), cGold, uGoldMix * smoothstep(0.35, 0.9, fineEdge));
  float audioPulse = 0.85 + 0.30 * bassEnv;
  vec3 col = bg + edgeCol * (primaryEdge * 0.95 + fineEdge * (0.65 + 0.25 * bassEnv)) * uGlow * audioPulse;
  col = acesApprox(col);

  gl_FragColor = vec4(col, 1.0);
}
