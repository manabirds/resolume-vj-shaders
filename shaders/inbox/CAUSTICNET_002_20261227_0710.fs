/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep underwater dual-layer optical caustic network with perspective-tilted interference planes, RGB prism dispersion, volumetric depth fog, and bilateral mirror stepped geometric arches.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

float causticWaveSum(vec2 p, float loopAngle, float drift) {
  float sum = 0.0;
  const int WAVES = 7;
  for (int i = 0; i < WAVES; i++) {
    float fi = float(i);
    float ang = fi * 0.8975979 + drift * 0.35;
    vec2 dir = vec2(cos(ang), sin(ang));
    float freq = 1.0 + fi * 0.31;
    float phase = loopAngle * (1.0 + mod(fi, 2.0)) + fi * 1.37;
    sum += sin(dot(p, dir) * freq + phase + 0.55 * cos(dot(p, dir.yx) * 0.8 - loopAngle));
  }
  return sum / float(WAVES);
}

vec3 dispersedCaustics(vec2 p, float loopAngle, float drift, float disp, float focus) {
  vec2 offsetDir = normalize(p + vec2(0.001, 0.001)) * disp;
  float rVal = causticWaveSum(p + offsetDir, loopAngle, drift);
  float gVal = causticWaveSum(p, loopAngle, drift);
  float bVal = causticWaveSum(p - offsetDir, loopAngle, drift);

  float rRidge = pow(clamp(0.04 / (abs(rVal) + 0.04), 0.0, 1.0), focus);
  float gRidge = pow(clamp(0.04 / (abs(gVal) + 0.04), 0.0, 1.0), focus);
  float bRidge = pow(clamp(0.04 / (abs(bVal) + 0.04), 0.0, 1.0), focus);
  return vec3(rRidge, gRidge, bRidge);
}

float underwaterArchShafts(vec2 uv, float loopAngle, float sparkle) {
  vec2 muv = vec2(abs(uv.x), uv.y);
  float stepCol = floor(muv.x * 8.0) / 8.0;
  float archTop = 0.62 - 0.85 * stepCol * stepCol;
  float archMask = smoothstep(archTop + 0.06, archTop - 0.08, muv.y);
  float archContour = exp(-abs(muv.y - archTop) / max(fwidth(muv.y - archTop), 0.003) * 0.7);
  float pillarRib = exp(-abs(fract(muv.x * 5.0) - 0.5) * 20.0) * smoothstep(0.24, 0.58, muv.x);
  float sweepPos = cos(loopAngle - muv.x * 1.9) * 0.45;
  float vertPulse = exp(-abs(muv.y - sweepPos) * 6.5) * smoothstep(0.32, 0.75, muv.x);
  return archContour * 0.42 + (pillarRib * 0.35 + vertPulse * (0.65 + 0.7 * sparkle)) * archMask;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float tilt = 1.0 / max(1.18 - uv.y * 0.48, 0.25);

  vec2 planeNear = vec2(uv.x * tilt, uv.y * tilt + 0.35) * uScale;
  vec2 planeFar = vec2(uv.x * (tilt * 1.45), uv.y * (tilt * 1.45) - 0.5) * (uScale * 1.25);

  float dispAmt = uDispersion * (1.0 + 1.25 * high);
  vec3 cNear = dispersedCaustics(planeNear, loopAngle, med, dispAmt, uFocus);
  vec3 cFar = dispersedCaustics(planeFar, -loopAngle, med * 0.7, dispAmt * 0.7, uFocus * 0.9);

  float depthFog = exp(-max(0.45 - uv.y, 0.0) * 1.65);
  vec3 abyssCol = mix(vec3(0.01, 0.04, 0.11), vec3(0.03, 0.15, 0.28), smoothstep(-0.6, 0.7, uv.y));
  vec3 nearTint = vec3(0.28, 0.92, 1.0) * (1.0 + 0.75 * bass);
  vec3 farTint = vec3(0.14, 0.48, 0.95);

  float archLight = underwaterArchShafts(uv, loopAngle, high);
  vec3 causticAccum = (cNear * nearTint + cFar * farTint * 0.65) * uGlow * depthFog;
  vec3 archGlow = mix(vec3(0.08, 0.65, 0.95), vec3(0.85, 0.55, 1.0), high) * archLight * uGlow;

  vec3 col = abyssCol + causticAccum + archGlow * (0.55 + 0.6 * bass);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
