/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stereographic projection of 4D Hopf fibration linked great circles forming a floating torus halo with guaranteed dark center safe zone.",
  "CREDIT": "vj-workspace auto patch Batch 23",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HOPFRING", "GEOMETRIC", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 1.5 },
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

  float t = TIME * uSpeed + 0.45 * midEnv;
  float safeGap = max(uCenterGap, 0.35);
  float r = length(uv);

  float ca = cos(t * 0.35);
  float sa = sin(t * 0.35);
  vec2 p = mat2(ca, -sa, sa, ca) * (uv / max(uScale, 0.25));

  vec3 cCyan = vec3(0.08, 0.86, 0.96);
  vec3 cViolet = vec3(0.54, 0.28, 0.96);
  vec3 cMagenta = vec3(0.95, 0.24, 0.72);
  vec3 accum = vec3(0.0);

  float majorR = safeGap + 0.20 + 0.03 * bassEnv;
  float minorR = 0.14 + 0.04 * bassEnv;

  const int NUM_FIBERS = 16;
  for (int i = 0; i < NUM_FIBERS; i++) {
    float fi = float(i) / float(NUM_FIBERS);
    float phi = fi * TAU + t * 0.9;
    float tilt = 0.55 + 0.35 * sin(t * 0.5 + fi * TAU);

    vec2 center = vec2(cos(phi), sin(phi)) * (majorR * 0.34);
    float rotA = phi + 0.5 * sin(t * 0.4);
    float cr = cos(rotA);
    float sr = sin(rotA);
    vec2 q = mat2(cr, sr, -sr, cr) * (p - center);
    q.y /= max(tilt, 0.32);

    float ringR = majorR * 0.68 + minorR * cos(phi * 2.0 - t);
    float d = abs(length(q) - ringR);
    float aa = max(fwidth(d), 0.002);
    float line = 1.0 - smoothstep(0.0, aa * 2.0, d);
    float halo = exp(-d * 38.0) * 0.26 * uGlow;

    vec3 fiberCol = mix(mix(cCyan, cViolet, 0.5 + 0.5 * sin(phi + t)), cMagenta, clamp(0.25 + 0.55 * highEnv, 0.0, 1.0));
    accum += fiberCol * (line * 0.95 + halo) * 0.42;
  }

  float centerMask = smoothstep(safeGap * 0.92, safeGap + 0.05, r);
  float outerMask = 1.0 - smoothstep(0.92, 1.06, r);
  vec3 col = acesApprox(accum * centerMask * outerMask);

  float alpha = layer3Alpha(col, 0.02, 0.08) * centerMask;
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
