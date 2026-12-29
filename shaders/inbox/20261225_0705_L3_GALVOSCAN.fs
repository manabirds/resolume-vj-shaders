/*{
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis ILDA galvanometer laser scan wings with razor-sharp mirrored geometric segments and hot white dwell points at vertices.",
  "CREDIT": "vj-workspace auto patch Batch 23",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GALVOSCAN", "CYBERPUNK", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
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

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bassEnv = pow(shapedFft(audioBass, TIME, 0.5), 2.5) * uAudioGain;
  float midEnv = pow(shapedFft(audioMed, TIME, 0.25), 2.0) * uAudioGain;
  float highEnv = pow(shapedFft(audioHigh, TIME, 0.8), 2.0) * uAudioGain;

  float t = TIME * uSpeed;
  vec2 p = vec2(abs(uv.x), uv.y);

  vec3 cCyan = vec3(0.06, 0.88, 0.98);
  vec3 cMagenta = vec3(0.98, 0.22, 0.74);
  vec3 accum = vec3(0.0);

  float dihedral = 0.35 * sin(t * 1.1 + midEnv * 1.4);
  float punch = 0.85 + 0.45 * bassEnv;

  const int NUM_BEAMS = 12;
  for (int i = 0; i < NUM_BEAMS; i++) {
    float fi = float(i) / float(NUM_BEAMS - 1);
    float fanAng = (fi - 0.45) * (0.95 * uSpread) + dihedral;
    float reach = (0.38 + 0.42 * fi) * uSpread;

    vec2 a = vec2(0.08 + 0.06 * sin(t * 1.3 + fi * 3.0), -0.18 + 0.36 * fi);
    vec2 b = a + vec2(cos(fanAng), sin(fanAng)) * reach;

    float dwell = 0.0;
    float d = sdSegmentDwell(p, a, b, dwell);
    float aa = max(fwidth(d), 0.0016);
    float beam = 1.0 - smoothstep(0.0, aa * 1.8, d);
    float halo = exp(-d * 44.0) * 0.28 * uGlow;

    float alt = 0.5 + 0.5 * sin(fi * 6.0 - t * 2.4 + highEnv * 3.14159);
    vec3 beamCol = mix(cCyan, cMagenta, alt);

    accum += beamCol * (beam * 1.05 + halo) * punch * 0.45;
    accum += vec3(1.0) * dwell * uDwell * (0.45 + 0.35 * bassEnv) * 0.38;
  }

  float edgeFade = 1.0 - smoothstep(0.95, 1.12, length(uv));
  vec3 col = acesApprox(accum * edgeFade);

  float alpha = layer3Alpha(col, 0.02, 0.08);
  col *= alpha;

  gl_FragColor = vec4(col, alpha);
}
