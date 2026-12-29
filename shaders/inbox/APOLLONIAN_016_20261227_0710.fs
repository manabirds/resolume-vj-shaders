/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian tangent-circle fractal with multi-octave trigonometric domain warping, gradient-normalized iso-contour filaments, and harmonic breathing.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 apollonianWarp(vec2 p, float loopPhase, float lowDrive) {
  const int WARP_OCT = 3;
  vec2 w = p;
  float amp = 0.075 * (1.0 + 0.6 * lowDrive);
  float freq = 2.2;
  for (int k = 0; k < WARP_OCT; k++) {
    w += amp * vec2(sin(w.y * freq + loopPhase), cos(w.x * freq - loopPhase));
    freq *= 1.95;
    amp *= 0.5;
  }
  return w;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPhase = 6.2831853 * fract(TIME / 8.0) * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float lowDrive = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float breath = 1.0 + 0.1 * sin(loopPhase) + 0.25 * lowDrive;
  vec2 p = apollonianWarp(uv * uScale * breath, loopPhase, lowDrive);

  const int ITER = 8;
  float s = 1.0;
  float minRing = 10.0;
  for (int i = 0; i < ITER; i++) {
    p = abs(p - floor(p + 0.5)) - 0.25 + uFoldOffset * 0.35;
    float r2 = max(dot(p, p), 0.0001);
    float inv = (1.18 + 0.08 * sin(loopPhase + float(i))) / r2;
    p *= inv;
    s *= inv;
    minRing = min(minRing, abs(length(p) - 0.85) / max(s, 0.001));
  }

  float rawField = length(p) / max(s, 0.001);
  float isoGrad = max(fwidth(rawField), 0.001);
  float isoFilament = exp(-abs(sin(rawField * 18.0)) / (isoGrad * 24.0 + 0.18));
  float tangentRing = uGlow / max(minRing + uGlow * 0.35, 0.002);

  vec3 cyanCol = vec3(0.08, 0.88, 1.0);
  vec3 goldCol = vec3(1.0, 0.76, 0.22);
  vec3 col = mix(cyanCol, goldCol, 0.5 + 0.5 * sin(rawField * 12.0 + loopPhase)) * tangentRing;
  col += mix(goldCol, vec3(1.0, 0.98, 0.92), 0.5) * isoFilament * (0.65 + 1.1 * lowDrive);
  col = (1.0 - exp(-col * 1.3));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float rawAlpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  float alpha = uAlphaMode ? rawAlpha : 1.0;
  gl_FragColor = vec4(col, alpha);
}
