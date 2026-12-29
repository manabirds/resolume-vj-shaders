/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-layer deep underwater optical caustic light network with hyperbolic geodesic folding, volumetric depth fog, and RGB prism dispersion",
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
const int WAVES = 7;

vec2 geodesicWarp(vec2 p, float tPhase) {
  float r2 = max(dot(p, p), 0.12);
  vec2 inv = p / r2;
  vec2 folded = mix(p, inv * 0.65, 0.24);
  float ang = atan(folded.y, folded.x);
  folded += vec2(cos(ang + 1.57), sin(ang + 1.57)) * 0.08 * sin(length(folded) * 3.0 - tPhase);
  return folded;
}

float causticField(vec2 p, float tPhase, float focusPow) {
  float ridgeSum = 0.0;
  float gradSum = 0.0;
  for (int i = 0; i < WAVES; i++) {
    float fi = float(i);
    float theta = fi * 0.8975979 + 0.31;
    vec2 dir = vec2(cos(theta), sin(theta));
    float freq = 1.35 + fi * 0.28;
    float arg = dot(p, dir) * freq + tPhase * (1.0 + mod(fi, 2.0)) * (fi < 3.5 ? 1.0 : -1.0);
    ridgeSum += sin(arg) * (0.85 - fi * 0.07);
    gradSum += cos(arg * 1.414) * 0.45;
  }
  float ridge = ridgeSum * 0.32 + gradSum * 0.22;
  return pow(clamp(1.0 / (abs(ridge) + 0.04), 0.0, 25.0), focusPow);
}

vec3 sampleCausticRGB(vec2 p, float tPhase, float focusPow, float disp) {
  vec2 shift = normalize(p + vec2(0.001, 0.002)) * disp;
  float r = causticField(p + shift, tPhase, focusPow);
  float g = causticField(p, tPhase, focusPow);
  float b = causticField(p - shift, tPhase, focusPow);
  return vec3(r, g, b);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float loop8 = TIME * (TAU / 8.0);
  float speedQuant = max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);
  float phase = loop8 * speedQuant;

  vec2 drift = vec2(sin(phase + med * 1.2), cos(phase - med * 0.9)) * 0.22;
  float zNear = 1.0 / max(1.15 - uv.y * 0.42, 0.28);
  float zFar = 1.0 / max(1.65 - uv.y * 0.55, 0.35);

  vec2 pNear = geodesicWarp(vec2(uv.x * zNear, zNear * 0.72) * uScale * 0.45 + drift, phase);
  vec2 pFar = geodesicWarp(vec2(uv.x * zFar, zFar * 0.72) * uScale * 0.62 - drift * 0.7, -phase);

  float dispAmt = uDispersion * (1.0 + high * 1.65);
  float focusAmt = uFocus + bass * 0.32;

  vec3 cNear = sampleCausticRGB(pNear, phase, focusAmt, dispAmt);
  vec3 cFar = sampleCausticRGB(pFar, phase * 0.5, max(0.6, focusAmt * 0.82), dispAmt * 1.35);

  float fogDepth = smoothstep(-0.75, 0.65, uv.y);
  float radialPerim = smoothstep(0.35, 1.05, length(uv));
  float perimShimmer = radialPerim * (0.25 + high * 0.85) * (0.5 + 0.5 * sin(atan(uv.y, uv.x) * 6.0 + phase * 2.0));

  vec3 abyssFog = mix(vec3(0.015, 0.085, 0.16), vec3(0.004, 0.025, 0.075), fogDepth);
  vec3 nearTint = vec3(0.24, 0.92, 1.00);
  vec3 farTint = vec3(0.12, 0.46, 0.94);

  vec3 col = abyssFog;
  col += cNear * nearTint * 0.045 * uGlow * (1.0 + bass * 0.95) * (1.0 - 0.35 * fogDepth);
  col += cFar * farTint * 0.032 * uGlow * (0.7 + med * 0.8);
  col += vec3(0.35, 0.95, 0.88) * perimShimmer * 0.22 * uGlow;

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
