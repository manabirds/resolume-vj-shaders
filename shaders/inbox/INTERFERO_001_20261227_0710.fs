/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "INTERFERO: Mach-Zehnder optical interferometer fringes with RGB wavelength dispersion, polar log-spiral counter-interference, and center-safe DJ logo protection. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFringeDensity", "TYPE": "float", "DEFAULT": 22.0, "MIN": 6.0, "MAX": 50.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

float computeFringe(vec2 uv, float r, float logR, float theta, float lambdaScale, float phaseShift, float tiltAng, float loop8, float bass, float med) {
  vec2 beamDir = vec2(cos(tiltAng), sin(tiltAng));
  vec2 srcOffset = vec2(0.18 * cos(loop8), 0.18 * sin(loop8));
  float sphericalWave = length(uv - srcOffset);
  float planarWave = dot(uv, beamDir);

  float spiralA = sin(logR * 5.5 + theta * 4.0 - loop8 * 2.0 - med * 1.4);
  float spiralB = sin(logR * 5.5 - theta * 4.0 + loop8 * 2.0 + med * 0.9);
  float beatRipple = 0.22 * cos(r * uFringeDensity * 0.65 - loop8 * 3.0 - bass * 5.5);

  float opd = (sphericalWave - planarWave) * uFringeDensity * lambdaScale + phaseShift + 0.55 * (spiralA * spiralB) + beatRipple;
  float aa = clamp(1.0 - fwidth(opd) * 0.18, 0.15, 1.0);
  float crest = 0.5 + 0.5 * cos(opd);
  return pow(max(crest, 0.0), 5.0) * aa;
}

float layer3Alpha(inout vec3 col) {
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop8 = TIME * 0.78539816339;
  float tMotion = TIME * uSpeed;

  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float r = length(uv);
  float gap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(gap - 0.03, gap + 0.07, r);
  float outerVignette = smoothstep(0.95, 0.52, r);

  float theta = atan(uv.y, uv.x + 1e-6);
  float logR = log(max(r, 1e-4));

  float phaseShift = loop8 * 2.0 + tMotion * 1.8 + bass * 4.2;
  float tiltAng = 0.45 + 0.55 * sin(loop8) + med * 1.35;
  float disp = uDispersion * (0.6 + 1.1 * high);

  float fR = computeFringe(uv, r, logR, theta, 1.0 + disp * 0.085, phaseShift, tiltAng, loop8, bass, med);
  float fG = computeFringe(uv, r, logR, theta, 1.0, phaseShift, tiltAng + 0.02 * disp, loop8, bass, med);
  float fB = computeFringe(uv, r, logR, theta, 1.0 - disp * 0.085, phaseShift, tiltAng + 0.04 * disp, loop8, bass, med);

  vec3 baseLaser = vec3(fR, fG, fB);
  vec3 tintA = vec3(0.08, 0.92, 0.85);
  vec3 tintB = vec3(0.62, 0.25, 1.0);
  vec3 tintC = vec3(1.0, 0.42, 0.22);

  float hueMix = 0.5 + 0.5 * sin(logR * 3.0 + theta * 2.0 - loop8);
  vec3 gradient = mix(tintA, tintB, hueMix);
  gradient = mix(gradient, tintC, clamp(disp * 0.85, 0.0, 0.8) * pow(max(fR, 0.0), 1.5));

  vec3 col = baseLaser * gradient * (0.85 + 1.15 * uGlow);
  col += baseLaser * 0.28 * (0.4 + high);
  col *= centerMask * outerVignette;

  col = (1.0 - exp(-col * 1.3));
  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
