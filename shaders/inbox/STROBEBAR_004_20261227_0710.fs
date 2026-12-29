/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric architectural stage blinder strobe light bars with quantized DMX LED cells and polar logarithmic spiral beat interference on pitch-black background.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.2, "MAX": 1.2 },
    { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 36.0 },
    { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.45 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
const float TAU = 6.28318530718;

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float sdSegmentProj(vec2 p, vec2 a, vec2 b, out float tSeg) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  tSeg = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
  return length(pa - ba * tSeg);
}

float dmxStrobeCell(float tSeg, float density, float duty, float phase, float seed) {
  float cellIdx = floor(tSeg * density);
  float cellFrac = fract(tSeg * density);
  float cellShape = smoothstep(0.08, 0.22, cellFrac) * (1.0 - smoothstep(0.78, 0.92, cellFrac));
  float rndPhase = hash11(cellIdx + seed * 19.7);
  float strobeOsc = fract(phase + rndPhase);
  float gate = step(strobeOsc, clamp(duty, 0.05, 0.45));
  return cellShape * (0.12 + 0.88 * gate);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 pSym = vec2(abs(uv.x), uv.y) / uScale;

  float lowEnv  = max(pow(clamp(uAudioLow,  0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float midEnv  = max(pow(clamp(uAudioMid,  0.0, 1.0), 2.5), pow(clamp(audioMed,  0.0, 1.0), 2.5));
  float highEnv = max(pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), pow(clamp(audioHigh, 0.0, 1.0), 2.5));

  float tLoop = TIME * (TAU / 8.0) * uSpeed;
  float strobeClock = TIME * max(uSpeed, 0.05) * 2.0;

  float rad = length(pSym);
  float logR = log(max(rad, 0.02));
  float ang = atan(pSym.y, pSym.x);
  float spiralA = 0.5 + 0.5 * cos(ang * 4.0 + logR * 5.5 - tLoop * 2.0);
  float spiralB = 0.5 + 0.5 * cos(ang * 4.0 - logR * 5.5 + tLoop * 2.0);
  float beatRipple = 0.5 + 0.5 * sin(rad * 14.0 - tLoop * 4.0 - lowEnv * 3.0);
  float spiralInterf = mix(0.45, 1.25, spiralA * spiralB * (0.65 + 0.55 * beatRipple));

  const int NUM_BARS = 8;
  vec3 col = vec3(0.0);
  float duty = min(uStrobeDuty, 0.45) * (0.75 + 0.55 * lowEnv + 0.35 * highEnv);

  for (int i = 0; i < NUM_BARS; i++) {
    float fi = float(i) / float(NUM_BARS - 1);
    vec2 center = vec2(0.16 + fi * 0.58, (fi - 0.5) * 0.42 + 0.06 * sin(tLoop + fi * 2.5));
    float barAng = uBarAngle * (0.6 + 0.6 * fi) + 0.12 * cos(tLoop + fi * 1.7) + 0.25 * midEnv;
    vec2 dir = vec2(cos(barAng), sin(barAng)) * 0.16;

    float tSeg;
    float d = sdSegmentProj(pSym, center - dir, center + dir, tSeg);
    float fw = max(fwidth(d), 0.0018);

    float core = smoothstep(fw * 2.0, 0.0, d);
    float tightHalo = 0.42 * exp(-d * 48.0);
    float cell = dmxStrobeCell(tSeg, floor(uDotDensity), duty, strobeClock + fi * 0.37, float(i) + 1.0);
    float flash = cell * spiralInterf * (0.7 + 1.25 * lowEnv + 0.85 * highEnv);

    vec3 haloCol = mix(vec3(0.12, 0.72, 1.0), vec3(0.32, 0.16, 0.92), clamp(d * 24.0, 0.0, 1.0));
    vec3 barCol = vec3(0.96, 0.99, 1.0) * core + haloCol * tightHalo;

    col += barCol * flash;
  }

  col *= (0.42 + 0.68 * uGlow);
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
