/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Liquid-chrome metaballs with analytical gradient normals, kaleidoscopic N-fold sector folding around a dark center logo safe zone, and neon rim lighting.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBlobCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uSmoothness", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.05, "MAX": 0.35 },
    { "NAME": "uChromeContrast", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.72 }
  ]
}*/
vec3 studioCosinePalette(float t) {
  vec3 a = vec3(0.45, 0.52, 0.62);
  vec3 b = vec3(0.42, 0.45, 0.48);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.32, 0.62);
  return a + b * cos(6.2831853 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPhase = 6.2831853 * fract(TIME / 8.0) * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float lowDrive = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);

  float safeGap = max(uCenterGap, 0.35);
  float rad = length(uv);
  float ang = atan(uv.y, uv.x);
  float sector = 6.2831853 / 6.0;
  float foldAng = abs(mod(ang + 0.5 * sector, sector) - 0.5 * sector);
  vec2 kuv = vec2(cos(foldAng), sin(foldAng)) * rad;

  const int MAX_BLOBS = 10;
  int activeCount = int(uBlobCount + 0.5);
  float phi = 0.0;
  vec2 grad = vec2(0.0);
  float eps = 0.008;

  for (int i = 0; i < MAX_BLOBS; i++) {
    if (i < activeCount) {
      float fi = float(i);
      float orbitR = safeGap + 0.14 + 0.12 * sin(fi * 1.7 + loopPhase);
      float orbitA = fi * 0.6283185 + loopPhase * (0.5 + 0.25 * mod(fi, 2.0));
      vec2 center = vec2(cos(orbitA), sin(orbitA)) * orbitR;
      float blobR = (0.095 + 0.025 * cos(fi * 2.3)) * (1.0 + 0.42 * lowDrive);
      vec2 d = kuv - center;
      float denom = dot(d, d) + eps;
      float r2 = blobR * blobR;
      phi += r2 / denom;
      grad += (-2.0 * r2 / (denom * denom)) * d;
    }
  }

  float thresh = 1.0 / max(uSmoothness * 7.5, 0.1);
  float surfaceMask = smoothstep(thresh - 0.35, thresh + 0.25, phi);
  float rimGlow = exp(-abs(phi - thresh) * 2.4) * (0.85 + 1.4 * lowDrive);

  vec3 N = normalize(vec3(grad, 1.45));
  vec3 I = normalize(vec3(uv, -1.2));
  vec3 R = reflect(I, N);
  float envCoord = R.y * 0.5 + R.x * 0.35 + loopPhase * 0.15;
  vec3 chrome = pow(clamp(studioCosinePalette(envCoord), 0.0, 1.5), vec3(uChromeContrast));
  vec3 neonRim = mix(vec3(0.08, 0.88, 1.0), vec3(0.75, 0.22, 1.0), 0.5 + 0.5 * sin(foldAng * 4.0 + loopPhase));

  float safeMask = smoothstep(safeGap * 0.72, safeGap * 1.05, rad);
  vec3 darkChamber = vec3(0.015, 0.02, 0.045) + neonRim * exp(-abs(rad - safeGap) * 24.0) * (0.35 + 0.65 * lowDrive);
  vec3 col = mix(darkChamber, chrome * surfaceMask + neonRim * rimGlow, safeMask);
  col = (1.0 - exp(-col * 1.3));

  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
