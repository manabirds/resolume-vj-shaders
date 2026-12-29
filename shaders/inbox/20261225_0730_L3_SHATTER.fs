/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial Voronoi impact-glass fracture veins glowing strictly along crisp cell borders with pure pitch-black transparent shards.",
  "CREDIT": "vj-workspace auto patch Batch 24",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHATTER", "CYBERPUNK", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "uCrackWidth", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.01, "MAX": 0.09 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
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

float voronoiEdge(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float d1 = 8.0;
  float d2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.42 * sin(t + TAU * o);
      float d = length(g + o - f);
      if (d < d1) {
        d2 = d1;
        d1 = d;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  return d2 - d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 0.8), 2.0) * uAudioGain;

  float t = TIME * uSpeed + 0.3 * midEnv;
  float r = length(uv);
  vec2 dir = uv / max(r, 1e-4);

  vec2 warped = uv * uScale + dir * (0.45 * log(1.0 + r * 3.0) + 0.18 * sin(r * 6.0 - t * 0.8));
  float split = 0.008 * (0.25 + highEnv);

  float eR = voronoiEdge(warped + dir * split, t * 0.65);
  float eG = voronoiEdge(warped, t * 0.65);
  float eB = voronoiEdge(warped - dir * split, t * 0.65);

  float aa = max(fwidth(eG), 0.002);
  float w = max(uCrackWidth, 0.01);

  vec3 crackMask = vec3(
    1.0 - smoothstep(0.0, w + aa, eR),
    1.0 - smoothstep(0.0, w + aa, eG),
    1.0 - smoothstep(0.0, w + aa, eB)
  );
  float coreLine = 1.0 - smoothstep(0.0, w * 0.35 + aa, eG);
  float halo = exp(-eG * 28.0) * 0.25;

  float waveR = fract(t * 0.45) * 1.15;
  float shockwave = exp(-pow(r - waveR, 2.0) * 32.0) * (0.35 + 1.15 * bassEnv);

  vec3 cCyan = vec3(0.22, 0.74, 0.97);
  vec3 veinCol = cCyan * crackMask * (0.85 + shockwave) + vec3(1.0) * coreLine * (0.55 + 0.65 * shockwave);
  veinCol += cCyan * halo * (0.65 + 0.55 * bassEnv);
  veinCol *= uGlow;

  float edgeFade = 1.0 - smoothstep(0.92, 1.12, r);
  vec3 col = acesApprox(veinCol * edgeFade);

  float alpha = layer3Alpha(col, 0.02, 0.08);
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
