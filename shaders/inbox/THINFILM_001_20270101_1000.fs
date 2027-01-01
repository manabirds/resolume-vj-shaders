/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Weightless translucent ribbon sheets drift diagonally through deep blackness, computing exact RGB optical path-difference interference bands that shimmer across delicate grazing folds.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 thinFilmSpectrum(float pathDiff) {
  return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32)));
}

vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { return smoothstep(floorLow, floorHigh, max(col.r, max(col.g, col.b))); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float bass = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioGain;
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.5) * uAudioGain;
  
  vec3 accum = vec3(0.0);
  const int RIBBONS = 5;
  for (int i = 0; i < RIBBONS; i++) {
    float fi = float(i);
    float phaseOff = fi * 1.2566;
    float yCurve = sin(uv.x * 2.5 + t + phaseOff) * 0.22 + cos(uv.x * 4.8 - t * 0.5) * 0.08 * (1.0 + bass);
    float dist = abs(uv.y - (yCurve + (fi - 2.0) * 0.12));
    
    float pathDiff = uFilmThickness * (1.2 / (dist * 18.0 + 0.2)) + high * 0.3 * sin(uv.x * 12.0 + t * 2.0);
    vec3 spectral = thinFilmSpectrum(pathDiff + hueShift);
    
    float sheet = exp(-dist * 22.0) * uGlow;
    float edgeGlint = 1.0 / (abs(dist - 0.03) * 60.0 + 1.0) * 0.7;
    accum += spectral * (sheet + edgeGlint);
  }
  
  float vig = smoothstep(0.9, 0.6, abs(uv.x));
  accum *= vig;
  accum = acesApprox(accum);
  
  float alpha = layer3Alpha(accum, 0.02, 0.08);
  gl_FragColor = vec4(accum * alpha, alpha);
}
