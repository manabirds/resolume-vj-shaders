/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A crisp CRT phosphor vector trace oscillates smoothly between a pure circle and a curved multi-point star around an unblemished pitch-black central emblem zone.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col, float floorLow, float floorHigh) {
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  return smoothstep(floorLow, floorHigh, lum);
}

float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);

  float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 0.5) * uAudioGain;
  float med = shapedFft(audioMed, TIME, 1.0) * uAudioGain;

  float starMod = cos(uPoints * theta + tLoop);
  float morphParam = clamp(uMorph + 0.35 * sin(tLoop) + 0.25 * bass, 0.0, 1.0);

  vec3 accumColor = vec3(0.0);
  vec3 colAmber = vec3(1.0, 0.702, 0.278);
  vec3 colCyan = vec3(0.133, 0.827, 0.933);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float trailPhase = tLoop - fi * 0.12;
    float starR = uCenterGap + 0.15 + (0.12 + 0.05 * med) * mix(1.0, 1.0 + 0.6 * cos(uPoints * theta + trailPhase), morphParam);
    float d = abs(r - starR);
    float lineW = max(fwidth(d), 0.0018);
    float beam = exp(-pow(d / lineW, 1.6) * 1.5) * (1.0 - fi * 0.22);
    float glow = exp(-d * (28.0 - fi * 4.0)) * uGlow * (0.8 + 0.5 * bass);
    vec3 c = mix(colAmber, colCyan, float(i) / 3.0);
    accumColor += c * (beam * 1.2 + glow);
  }

  // Enforce center protection safe zone
  float safeMask = smoothstep(uCenterGap * 0.9, uCenterGap * 1.05, r);
  accumColor *= safeMask;

  accumColor = acesApprox(accumColor);
  float alpha = clamp(max(accumColor.r, max(accumColor.g, accumColor.b)) * 1.3, 0.0, 1.0);
  alpha *= layer3Alpha(accumColor, 0.02, 0.08);

  gl_FragColor = vec4(accumColor, alpha);
}
