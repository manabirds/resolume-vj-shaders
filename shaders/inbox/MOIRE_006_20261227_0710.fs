/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Kaleidoscopic N-fold polar Moire laser interference grid with exponential beam falloff and center safe zone [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.35, "MAX": 0.70 }
  ]
}*/
mat2 moireRot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 kaleidoFold(vec2 p, float folds) {
  float r = length(p);
  float ang = atan(p.y, p.x);
  float sector = 6.28318530718 / folds;
  ang = abs(mod(ang + sector * 0.5, sector) - sector * 0.5);
  return vec2(cos(ang), sin(ang)) * r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.28318530718;
  float loopPhase = fract(TIME * 0.125) * tau;
  float spin = TIME * uSpeed * 0.78539816339;

  float fftPulse = max(pow(clamp(uAudioFFT, 0.0, 1.0), 2.5), pow(clamp(audioBass, 0.0, 1.0), 2.5));
  float med = pow(clamp(audioMed, 0.0, 1.0), 2.2);
  float high = pow(clamp(audioHigh, 0.0, 1.0), 2.0);

  vec2 kUV = kaleidoFold(moireRot(spin * 0.25 + med * 0.3) * uv, 6.0);
  vec2 offCenter = vec2(uOffset * cos(loopPhase), uOffset * sin(loopPhase)) * 0.45;
  float polarWave = sin(length(kUV - offCenter) * uDensity - loopPhase * 2.0);

  vec2 rotGrid = moireRot(0.65 + 0.35 * sin(loopPhase) + spin * 0.15) * kUV;
  float lineWave = sin(rotGrid.x * uDensity + loopPhase);

  float moireVal = polarWave * lineWave;
  float aa = max(fwidth(moireVal), 1e-4);
  float sharp = uSharpness * (1.0 + fftPulse * 0.5);
  float beam = exp(-abs(moireVal) * sharp) * smoothstep(2.2, 0.15, abs(moireVal) / (aa * 8.0));

  vec3 laserCyan = vec3(0.05, 0.92, 1.0);
  vec3 laserViolet = vec3(0.75, 0.22, 1.0);
  vec3 laserAmber = vec3(1.0, 0.65, 0.20);
  vec3 col = mix(laserCyan, laserViolet, 0.5 + 0.5 * sin(kUV.x * 6.0 + loopPhase));
  col = mix(col, laserAmber, clamp(high * 0.75 + 0.25 * cos(kUV.y * 8.0), 0.0, 1.0));
  col *= beam * (1.1 + fftPulse * 1.4);

  float safeGap = max(uCenterGap, 0.35);
  float centerMask = smoothstep(safeGap, safeGap + 0.05, length(uv));
  float outerMask = smoothstep(1.04, 0.68, length(uv));
  col *= centerMask * outerMask;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  if (!uAlphaMode) {
    alpha = 1.0;
  }
  gl_FragColor = vec4(col, alpha);
}
