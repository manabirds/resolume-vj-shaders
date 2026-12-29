/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Immersive Background] Dual-layer Z-parallax deep underwater optical caustic network with perspective planes, 3-wavelength RGB prism dispersion, and volumetric depth fog.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFocus", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.6, "MAX": 2.8 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec2 projectCausticPlane(vec2 uv, float baseDepth, float tilt, float driftX, float driftY) {
  float denom = max(0.55 + tilt * uv.y, 0.14);
  float z = baseDepth / denom;
  return vec2(uv.x * z + driftX, z * 1.15 + driftY);
}

float waveInterference(vec2 q, float t, float focus, float bass, float mid) {
  const int WAVES = 7;
  float sumRidge = 0.0;
  vec2 p = q;
  for (int i = 0; i < WAVES; i++) {
    float fi = float(i);
    float ang = fi * 2.39996323 + 0.18 * sin(t + fi);
    vec2 dir = vec2(cos(ang), sin(ang));
    float freq = 1.0 + 0.24 * fi;
    float wPhase = t * (1.0 + 0.35 * mod(fi, 3.0)) + mid * 1.6;
    float s = sin(dot(p, dir) * freq + wPhase);
    p += dir * (0.28 * cos(dot(p.yx, dir) * freq - wPhase));
    sumRidge += s;
  }
  float ridge = sumRidge / float(WAVES);
  float sharp = pow(1.0 / (abs(ridge) + 0.04), focus) * 0.042;
  return sharp * (1.0 + 0.75 * bass);
}

vec3 causticPlaneRGB(vec2 uv, float depth, float tilt, float driftX, float driftY, float t, float disp, float focus, float bass, float mid) {
  vec2 q = projectCausticPlane(uv, depth, tilt, driftX, driftY) * uScale * 0.45;
  vec2 shift = normalize(uv + vec2(0.001, 0.001)) * disp;
  float r = waveInterference(q - shift, t, focus, bass, mid);
  float g = waveInterference(q, t, focus, bass, mid);
  float b = waveInterference(q + shift, t, focus, bass, mid);
  return vec3(r, g, b);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float gain = clamp(uAudioGain, 0.0, 2.0);
  float bass = pow(clamp(audioBass * gain, 0.0, 1.0), 2.5);
  float mid = pow(clamp(audioMed * gain, 0.0, 1.0), 2.5);
  float high = pow(clamp(audioHigh * gain, 0.0, 1.0), 2.5);

  float t = (TIME * 0.78539816339 + phase * 6.28318530718) * max(uSpeed, 0.0);
  float disp = uDispersion * (1.0 + 0.75 * high);
  float driftA = 0.25 * sin(t) + mid * 0.35;
  float driftB = 0.25 * cos(t);

  vec3 nearCaustic = causticPlaneRGB(uv, 1.05, -0.48, driftA, driftB, t, disp, uFocus, bass, mid);
  vec3 farCaustic = causticPlaneRGB(uv, 2.05, 0.42, -driftB, driftA, -t * 0.75, disp * 1.4, uFocus * 0.9, bass * 0.7, mid);

  float fogNear = exp(-0.42 * abs(uv.y + 0.15));
  float fogFar = exp(-0.85 * (1.0 - uv.y * 0.35));

  vec3 abyssTop = vec3(0.02, 0.16, 0.32);
  vec3 abyssDeep = vec3(0.01, 0.04, 0.12);
  vec3 waterBg = mix(abyssDeep, abyssTop, smoothstep(-0.7, 0.7, uv.y));
  waterBg += vec3(0.02, 0.18, 0.26) * (0.35 + 0.65 * bass) * exp(-dot(uv, uv) * 1.2);

  vec3 nearTint = vec3(0.35, 0.95, 1.00);
  vec3 farTint = vec3(0.18, 0.58, 0.96);
  vec3 sparkle = pow(max(nearCaustic * farCaustic, vec3(0.0)), vec3(1.1)) * (0.35 + 1.2 * high);

  vec3 col = waterBg;
  col += nearCaustic * nearTint * fogNear * (0.75 + 0.7 * uGlow);
  col += farCaustic * farTint * fogFar * (0.55 + 0.5 * uGlow);
  col += sparkle * vec3(0.85, 0.98, 1.0) * uGlow;

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
