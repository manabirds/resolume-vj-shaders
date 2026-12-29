/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "SONOLUM: Acoustic cavitation sonoluminescence chamber with collapsing pressure-wave shells, polar log-spiral interference, and incandescent plasma core. [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float valueNoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float polarFbm(float ang, float logR, float tPhase) {
  float sum = 0.0;
  float amp = 0.5;
  vec2 pos = vec2(cos(ang), sin(ang)) * 2.4 + vec2(logR * 1.8 - tPhase, logR * 1.4 + tPhase * 0.6);
  const int OCT = 4;
  for (int i = 0; i < OCT; i++) {
    sum += amp * valueNoise(pos);
    pos = pos * 2.03 + vec2(1.7, -2.3);
    amp *= 0.5;
  }
  return sum;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  vec2 p = uv / max(uScale, 0.1);
  float r = length(p);
  float theta = atan(p.y, p.x + 1e-6);
  float logR = log(max(r, 1e-4));

  float fbm = polarFbm(theta, logR, loop8 * 0.5 + tMotion * 0.35);
  float spiralCW = sin(logR * 6.0 + theta * 5.0 - loop8 * 2.0 - med * 2.0);
  float spiralCCW = sin(logR * 6.0 - theta * 5.0 + loop8 * 2.0 + med * 1.2);
  float spiralField = 0.5 + 0.5 * spiralCW * spiralCCW;

  float bubbleR = 0.24 + 0.06 * sin(loop8 * 2.0 + tMotion * 0.4) - 0.08 * bass;
  float distRim = abs(r - bubbleR + 0.025 * (fbm - 0.5));
  float aaRim = max(fwidth(distRim), 0.002);
  float bubbleWall = smoothstep(0.006 + aaRim, 0.0, distRim) + exp(-distRim * 28.0) * 0.55;

  float shockPhase = r * uShockFreq - loop8 * 4.0 - bass * 5.5 + 1.4 * med * spiralField;
  float shockR = pow(max(0.5 + 0.5 * cos(shockPhase + 0.18), 0.0), 5.0);
  float shockG = pow(max(0.5 + 0.5 * cos(shockPhase), 0.0), 5.0);
  float shockB = pow(max(0.5 + 0.5 * cos(shockPhase - 0.18), 0.0), 5.0);
  vec3 shockHalo = vec3(shockR, shockG, shockB) * exp(-r * 2.2) * (0.35 + 0.55 * spiralField);

  float starSpokes = pow(max(0.5 + 0.5 * cos(theta * 6.0 + sin(loop8) * 1.5 + fbm * 4.0), 0.0), 3.0);
  float plasmaCore = exp(-r * (15.0 - 5.5 * bass)) * uPlasmaGain * (1.2 + 1.6 * bass);
  float tendrils = exp(-r * 5.2) * pow(max(fbm, 0.0), 2.2) * (0.7 + 1.4 * high) * (0.55 + 0.45 * starSpokes);

  vec3 chamberBg = mix(vec3(0.01, 0.018, 0.045), vec3(0.025, 0.04, 0.095), exp(-r * 1.8));
  vec3 rimTint = mix(vec3(0.15, 0.68, 1.0), vec3(0.65, 0.35, 1.0), spiralField);
  vec3 coreTint = mix(vec3(0.45, 0.85, 1.0), vec3(1.0, 0.92, 0.78), clamp(plasmaCore, 0.0, 1.0));

  vec3 col = chamberBg;
  col += shockHalo * vec3(0.45, 0.82, 1.05) * (0.55 + 0.7 * uGlow);
  col += rimTint * bubbleWall * (0.65 + 0.6 * uGlow);
  col += vec3(0.32, 0.72, 1.0) * tendrils * uPlasmaGain;
  col += coreTint * plasmaCore * (0.85 + 0.65 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
