/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An envelope-driven CRT vector ring snaps smoothly between a taut circle and curved star cusps with lingering phosphor persistence around an unblemished pitch-black core.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float starPolarRadius(float theta, float n, float morph) {
  float harmonic = cos(theta * n);
  float starDist = 1.0 + harmonic * 0.38 * morph;
  return starDist;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float bassEnv = shapedFft(audioBass, TIME, 1.25) * uAudioGain;
  float morphVal = clamp(uMorph + bassEnv * 0.35, 0.0, 1.0);

  vec3 amber = vec3(1.0, 0.7, 0.28);
  vec3 cyan = vec3(0.13, 0.83, 0.93);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 4; i++) {
    float lag = float(i) * 0.08;
    float rot = t + lag * 0.4;
    float starR = starPolarRadius(theta - rot, uPoints, morphVal) * max(uCenterGap, 0.35) * (1.0 + float(i) * 0.06);
    float d = abs(r - starR);
    float trace = smoothstep(0.015 + float(i) * 0.004, 0.0, d);
    float bloom = exp(-d * (35.0 - float(i) * 5.0)) * uGlow;
    vec3 traceCol = mix(cyan, amber, float(i) / 3.0 + hueShift);
    col += traceCol * (trace * 1.8 + bloom * 0.6) * (1.0 - float(i) * 0.2);
  }

  float mask = smoothstep(uCenterGap - 0.03, uCenterGap + 0.04, r);
  col *= mask;
  col = acesApprox(col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
