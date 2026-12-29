/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric polar oscilloscope standing-wave rings with logarithmic spiral interference and center logo safe zone.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uHarmonic", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 },
    { "NAME": "uWaveAmp", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.005, "MAX": 0.12 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359
#define TAU 6.28318530718

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float loopNorm = fract(TIME * max(uSpeed, 0.0) / 8.0);
  float animAng = TAU * loopNorm;

  float lowEnv = shapedFft(audioBass) * uAudioLow + 0.15 * shapedFft(audioVolume);
  float midEnv = shapedFft(audioMed) * uAudioMid;
  float highEnv = shapedFft(audioHigh) * uAudioHigh;

  float safeGap = max(uCenterGap, 0.35);
  vec2 scaledUv = uv / max(uScale, 0.25);
  float r = length(scaledUv);
  float theta = atan(scaledUv.y, scaledUv.x);

  float centerMask = smoothstep(safeGap, safeGap + 0.045, length(uv));
  float logR = log(max(r, 0.01));
  float harm = floor(uHarmonic + 0.5);

  float spiralA = sin(logR * 16.0 - animAng * 3.0 + theta * 2.0);
  float spiralB = cos(logR * 12.0 + animAng * 2.0 - theta * 3.0);
  float spiralField = pow(max(0.0, spiralA * spiralB), 2.0) * smoothstep(safeGap, safeGap + 0.12, r) * exp(-max(r - safeGap, 0.0) * 3.2);

  vec3 col = vec3(0.12, 0.45, 0.95) * spiralField * (0.25 + 0.55 * midEnv) * uGlow;

  const int NUM_RINGS = 6;
  for (int i = 0; i < NUM_RINGS; i++) {
    float fi = float(i);
    float normIdx = fi / float(NUM_RINGS - 1);
    float rBase = safeGap + 0.055 + fi * 0.068;

    float bandDrive = (i < 2) ? lowEnv : ((i < 4) ? midEnv : highEnv);
    float dirSign = (mod(fi, 2.0) < 0.5) ? 1.0 : -1.0;

    float spiralTwist = logR * 2.5 * dirSign;
    float ringPhase = animAng * (2.0 + fi) * dirSign + spiralTwist;
    float waveAmp = uWaveAmp * (0.55 + 1.45 * bandDrive);

    float targetR = rBase + waveAmp * sin(harm * theta + ringPhase);
    float echoR = rBase + waveAmp * 0.72 * sin(harm * theta + ringPhase - 0.55 * dirSign);

    float dMain = abs(r - targetR);
    float dEcho = abs(r - echoR);
    float fwMain = max(fwidth(dMain), 0.0018);
    float fwEcho = max(fwidth(dEcho), 0.0022);

    float coreMask = smoothstep(0.0045 + fwMain, 0.0005, dMain);
    float haloMask = exp(-dMain * 36.0) * 0.45;
    float echoMask = smoothstep(0.0035 + fwEcho, 0.0005, dEcho) * 0.35;

    vec3 innerCol = vec3(0.1, 0.92, 1.0);
    vec3 midCol = vec3(0.22, 0.48, 1.0);
    vec3 outerCol = vec3(0.78, 0.32, 0.96);
    vec3 ringCol = (normIdx < 0.5) ? mix(innerCol, midCol, normIdx * 2.0) : mix(midCol, outerCol, (normIdx - 0.5) * 2.0);
    vec3 hotCore = mix(ringCol, vec3(1.0, 0.98, 1.0), coreMask * 0.85);

    float beatRipple = 0.75 + 0.55 * sin(r * 24.0 - animAng * 4.0 * dirSign);
    col += (hotCore * (coreMask + haloMask) + ringCol * echoMask) * beatRipple * (0.7 + 0.8 * bandDrive) * uGlow;
  }

  col *= centerMask;
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float l3Alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  float alpha = uAlphaMode ? l3Alpha : 1.0;
  gl_FragColor = vec4(col, alpha);
}
