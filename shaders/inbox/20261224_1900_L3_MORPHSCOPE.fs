/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Envelope-triggered CRT vector oscilloscope ring morphing between a circle and a curved N-point star with dark center logo safe zone.",
  "CREDIT": "vj-workspace auto patch Batch 22",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MORPHSCOPE", "CYBERPUNK", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;

  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;

  float safeGap = max(uCenterGap, 0.35);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float nPts = floor(uPoints + 0.5);

  float morphEnv = clamp(uMorph + 0.32 * sin(t * 1.4) * (0.4 + midEnv) + 0.28 * bassEnv, 0.0, 1.0);
  float baseR = safeGap + 0.22 + 0.04 * bassEnv;

  vec3 amber = vec3(1.0, 0.702, 0.278);
  vec3 cyan = vec3(0.133, 0.827, 0.933);
  vec3 accum = vec3(0.0);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float echoScale = 1.0 + fi * 0.045;
    float echoPhase = t * (0.85 - fi * 0.12) - fi * 0.22;
    float starMod = cos(nPts * (theta + echoPhase));
    float curvedStar = 0.14 * (0.65 * starMod + 0.35 * cos(nPts * 2.0 * (theta + echoPhase)));
    float targetR = (baseR + morphEnv * curvedStar) * echoScale;

    float d = abs(r - targetR);
    float aa = max(fwidth(d), 0.0018);
    float trace = 1.0 - smoothstep(0.0, aa * (2.0 + fi * 0.6), d);
    float halo = exp(-d * (42.0 - fi * 7.0)) * 0.34 * uGlow;
    float echoWeight = exp(-fi * 0.55);

    vec3 tint = mix(amber, cyan, clamp(fi / 3.0 + 0.15 * sin(theta * 2.0 + t), 0.0, 1.0));
    accum += tint * (trace * 1.15 + halo) * echoWeight;
  }

  float centerMask = smoothstep(safeGap * 0.92, safeGap + 0.05, r);
  float outerMask = 1.0 - smoothstep(0.90, 1.04, r);
  vec3 col = acesApprox(accum * centerMask * outerMask);

  float alpha = layer3Alpha(col, 0.02, 0.08) * centerMask;
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
