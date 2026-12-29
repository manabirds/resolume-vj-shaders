/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Layer 4 acoustic cavitation sonoluminescence: dark fluid chamber with collapsing pressure-wave shells, dual-layer Z-parallax interference, 3-wavelength RGB chromatic dispersion, depth fog, and incandescent plasma core.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uShockFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 },
    { "NAME": "uPlasmaGain", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
const float TAU = 6.28318530718;

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float polarNoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float polarFbm(float r, float theta, float t) {
  const int OCT = 4;
  float sum = 0.0;
  float amp = 0.5;
  float freq = 3.0;
  for (int i = 0; i < OCT; i++) {
    vec2 coord = vec2(cos(theta), sin(theta)) * freq + vec2(r * freq * 1.4 - t, t * 0.45);
    sum += amp * polarNoise(coord);
    freq *= 2.05;
    amp *= 0.5;
  }
  return sum;
}

float evalShockShell(float r, float bubbleR, float freq, float phase, float fbmVal) {
  float wave = 0.5 + 0.5 * cos((r - bubbleR) * freq - phase + fbmVal * 1.8);
  float env = exp(-abs(r - bubbleR) * 3.8);
  float shell = pow(wave, 3.5) * env;
  float fw = max(fwidth(r), 0.002);
  float rim = smoothstep(0.032 + fw, 0.0, abs(r - bubbleR)) * 0.85;
  return shell + rim;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv / uScale;

  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float med  = pow(clamp(audioMed,  0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;

  float tLoop = TIME * (TAU / 8.0) * uSpeed;
  float collapseCycle = 0.5 + 0.5 * sin(tLoop * 2.0);
  float bubbleR = mix(0.14, 0.34, collapseCycle) * (1.0 - 0.28 * bass);
  float flashIntensity = pow(1.0 - collapseCycle, 3.0) + bass * 0.85;

  float r = length(p);
  float theta = atan(p.y, p.x);
  float tendrilFbm = polarFbm(r, theta, tLoop * 1.5 + high * 1.2);
  float tendrilMask = pow(clamp(1.0 - abs(tendrilFbm - 0.5) * 3.2, 0.0, 1.0), 2.0);

  float disp = 0.012 + 0.014 * (med + high);
  float sR = evalShockShell(r + disp, bubbleR, uShockFreq * (1.0 + 0.3 * med), tLoop * 3.0, tendrilFbm);
  float sG = evalShockShell(r,        bubbleR, uShockFreq * (1.0 + 0.3 * med), tLoop * 3.0, tendrilFbm);
  float sB = evalShockShell(r - disp, bubbleR, uShockFreq * (1.0 + 0.3 * med), tLoop * 3.0, tendrilFbm);
  vec3 shockFront = vec3(sR, sG, sB);

  vec2 pBack = p * 0.82 + vec2(0.02 * sin(tLoop), 0.02 * cos(tLoop));
  float rBack = length(pBack);
  float shockRear = evalShockShell(rBack, bubbleR * 1.28, uShockFreq * 0.72, -tLoop * 1.8, tendrilFbm);
  float zInterf = 0.75 + 0.25 * cos((sG - shockRear) * 4.0);

  float starRays = pow(abs(cos(theta * 3.0 + tLoop * 0.5)), 8.0) * exp(-r * 6.5);
  float plasmaCore = exp(-r * (14.0 - 4.0 * flashIntensity)) * (0.85 + 0.85 * flashIntensity);
  float corona = tendrilMask * exp(-r * 4.2) * (0.35 + 0.75 * high);

  float depthFog = exp(-r * 0.95);
  vec3 chamberBg = vec3(0.006, 0.014, 0.032) * (1.0 - 0.45 * clamp(r, 0.0, 1.2));
  vec3 shockTint = mix(vec3(0.08, 0.48, 0.96), vec3(0.28, 0.92, 1.0), clamp(sG, 0.0, 1.0));
  vec3 rearTint  = vec3(0.22, 0.14, 0.65);
  vec3 coreTint  = mix(vec3(0.45, 0.82, 1.0), vec3(1.0, 0.97, 0.92), clamp(plasmaCore, 0.0, 1.0));

  vec3 col = chamberBg;
  col += shockFront * shockTint * zInterf * (0.55 + 0.55 * uGlow) * depthFog;
  col += vec3(shockRear * 0.35) * rearTint * depthFog;
  col += (plasmaCore + starRays * 0.55 + corona) * coreTint * uPlasmaGain * (0.55 + 0.55 * uGlow);

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
