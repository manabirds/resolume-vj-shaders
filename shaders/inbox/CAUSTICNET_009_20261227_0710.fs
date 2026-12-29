/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Deep-sea dual-layer 3D perspective optical caustic network with volumetric fog and RGB prism dispersion",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec2 causticTrigDomain(vec2 p, float ph, float breath) {
  float a = 0.16 + 0.10 * breath;
  p += a * vec2(sin(p.y * 1.7 + ph), cos(p.x * 1.5 - ph));
  p += a * 0.55 * vec2(cos(p.y * 3.3 - ph * 2.0), sin(p.x * 3.1 + ph * 2.0));
  p += a * 0.25 * vec2(sin(p.x * 5.7 + p.y * 2.3 + ph), cos(p.y * 5.3 - p.x * 2.7 - ph));
  return p;
}

float causticRidgeEval(vec2 p, float ph, float focusPow) {
  float sumWave = 0.0;
  const int WAVES = 7;
  for (int i = 0; i < WAVES; i++) {
    float fi = float(i);
    float ang = fi * 0.8975979 + 0.35 * sin(ph + fi);
    vec2 dir = vec2(cos(ang), sin(ang));
    float s = sin(dot(p, dir) * (1.2 + fi * 0.28) + ph * (1.0 + mod(fi, 2.0)) + fi * 1.1);
    sumWave += s;
  }
  float ridge = sumWave / float(WAVES);
  float isoGrad = max(fwidth(ridge), 1e-4);
  float isoFilament = smoothstep(2.2, 0.2, abs(ridge) / isoGrad) * 0.45;
  float focalPeak = pow(1.0 / (abs(ridge) + 0.04), focusPow) * 0.055;
  return focalPeak + isoFilament;
}

vec3 causticLayerRGB(vec2 planeUV, float ph, float disp, float focusPow, float breath) {
  vec2 warped = causticTrigDomain(planeUV, ph, breath);
  float rCh = causticRidgeEval(warped + vec2(disp, disp * 0.4), ph, focusPow);
  float gCh = causticRidgeEval(warped, ph, focusPow);
  float bCh = causticRidgeEval(warped - vec2(disp, -disp * 0.4), ph, focusPow);
  return vec3(rCh, gCh, bCh);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float drift = TIME * uSpeed * 0.78539816339;

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.2) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0) * uAudioGain;

  float breath = 0.5 + 0.5 * sin(loopPhase) + bass * 0.8;
  float dispAmt = uDispersion * (1.0 + high * 1.35);
  vec2 currentShift = vec2(cos(loopPhase) * 0.35 + med * 0.45, sin(loopPhase) * 0.25);

  float zNear = max(0.75 + 0.52 * uv.y, 0.28);
  vec2 nearUV = (vec2(uv.x, uv.y - 0.2) / zNear) * uScale + currentShift;
  vec3 nearCaustic = causticLayerRGB(nearUV, loopPhase + drift * 0.35, dispAmt, uFocus, breath);

  float zFar = max(1.35 + 0.85 * uv.y, 0.45);
  vec2 farUV = (vec2(uv.x * 1.15, uv.y + 0.15) / zFar) * (uScale * 1.35) - currentShift * 0.7;
  vec3 farCaustic = causticLayerRGB(farUV, -loopPhase + drift * 0.2, dispAmt * 1.25, uFocus * 0.88, breath);

  float depthFog = exp(-zNear * 0.72);
  float godRay = exp(-abs(uv.x - 0.15 * sin(loopPhase)) * 2.4) * smoothstep(-0.6, 0.65, uv.y);

  vec3 abyssBase = mix(vec3(0.01, 0.04, 0.11), vec3(0.03, 0.14, 0.26), smoothstep(-0.55, 0.6, uv.y));
  vec3 nearTint = vec3(0.32, 0.92, 1.0) * nearCaustic * (0.95 + bass * 1.35);
  vec3 farTint = vec3(0.18, 0.55, 0.96) * farCaustic * (0.65 + high * 0.85);

  vec3 col = abyssBase + (nearTint * depthFog + farTint * 0.55) * uGlow;
  col += vec3(0.14, 0.46, 0.68) * godRay * (0.35 + bass * 0.45);
  col = mix(col, abyssBase * 1.15, smoothstep(0.35, 1.15, length(uv)) * 0.38);

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
