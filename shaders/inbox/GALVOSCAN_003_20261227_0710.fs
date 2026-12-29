/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "GALVOSCAN: Simulated ILDA 2-axis galvanometer laser wings with Z-parallax optical planes, RGB dispersion, hot vertex dwell points, and center-safe DJ logo protection. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.68 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwellHot) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  float d = length(pa - ba * h);
  float dA = length(p - a);
  float dB = length(p - b);
  dwellHot = exp(-dA * 42.0) + exp(-dB * 36.0);
  return d;
}

vec3 evalWingLayer(vec2 muv, float zScale, float gap, float sweep, float spread, float dwellAmt, float bass, float high, float loop8) {
  vec2 p = muv * zScale;
  vec3 acc = vec3(0.0);
  const int SEGMENTS = 12;

  for (int i = 0; i < SEGMENTS; i++) {
    float fi = float(i);
    float frac = fi / float(SEGMENTS - 1);
    float fanAng = (frac - 0.5) * 1.35 * spread + sweep * (0.35 + 0.4 * frac);

    vec2 a = rot2(fanAng * 0.45) * vec2(gap + 0.04, 0.04 * sin(loop8 + fi * 0.7));
    vec2 b = rot2(fanAng) * vec2(gap + 0.32 + 0.14 * sin(fi * 1.3 + loop8 * 2.0), 0.0);

    float dwellHot;
    float d = sdSegmentDwell(p, a, b, dwellHot);
    float aa = max(fwidth(d), 0.0014);

    float beamCore = smoothstep(0.0026 + aa, 0.0, d) * (0.9 + 1.25 * bass);
    float beamGlow = exp(-d * 54.0) * 0.35 * uGlow;

    vec3 cCyan = vec3(0.05, 0.92, 1.0);
    vec3 cMagenta = vec3(1.0, 0.18, 0.78);
    float alt = 0.5 + 0.5 * sin(fi * 1.9 + loop8 * 2.0 + high * 3.5);
    vec3 beamCol = mix(cCyan, cMagenta, alt);

    acc += beamCol * (beamCore + beamGlow);
    acc += vec3(1.0, 0.96, 0.98) * dwellHot * dwellAmt * (0.45 + 0.7 * bass);
  }
  return acc;
}

vec3 acesApprox(vec3 x) {
  float a = 2.51;
  float b = 0.03;
  float c = 2.43;
  float d = 0.59;
  float e = 0.14;
  return clamp((x * (a * x + b)) / (x * (c * x + d) + e), 0.0, 1.0);
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float gap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(gap - 0.025, gap + 0.05, length(uv));

  vec2 muv = vec2(abs(uv.x), uv.y);
  float sweep = 0.55 * sin(loop8 + tMotion * 0.7) + 0.45 * med;
  float disp = 0.012 * uSpread * (0.4 + high);

  vec3 nearR = evalWingLayer(muv + vec2(disp, 0.0), 1.0, gap, sweep, uSpread, uDwell, bass, high, loop8);
  vec3 nearG = evalWingLayer(muv, 1.0, gap, sweep, uSpread, uDwell, bass, high, loop8);
  vec3 nearB = evalWingLayer(muv - vec2(disp, 0.0), 1.0, gap, sweep, uSpread, uDwell, bass, high, loop8);
  vec3 layerNear = vec3(nearR.r, nearG.g, nearB.b);

  vec3 layerFar = evalWingLayer(muv * rot2(0.08 * sin(loop8)), 1.36, gap, -sweep * 0.75, uSpread * 0.92, uDwell * 0.6, bass, high, loop8);
  vec3 col = layerNear + layerFar * 0.48;
  col *= centerMask;

  col = mix((1.0 - exp(-col * 1.3)), acesApprox(col), 0.45);
  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
