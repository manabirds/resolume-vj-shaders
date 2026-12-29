/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Floating optical thin-film interference ribbons evaluating RGB path-difference wavelengths folded across a sparse hexagonal lattice with a sweeping diagonal phase wave around a dark center safe zone. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.70 },
    { "NAME": "uLatticeScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 1.5, "MAX": 10.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

float shapedFft(float v) {
  return pow(clamp(v, 0.0, 1.0), 2.5);
}

vec3 thinFilmSpectrum(float pathDiff) {
  vec3 lambdaInv = vec3(1.0, 1.2218, 1.4130);
  vec3 phaseShift = vec3(0.0, 2.094395, 4.18879);
  return 0.5 + 0.5 * cos(pathDiff * TAU * lambdaInv - phaseShift);
}

vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

float layer3Alpha(vec3 col) {
  return clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

vec4 hexLatticeFold(vec2 p) {
  vec2 s = vec2(1.0, 1.7320508);
  vec2 a = mod(p, s) - s * 0.5;
  vec2 b = mod(p - s * 0.5, s) - s * 0.5;
  vec2 gv = (dot(a, a) < dot(b, b)) ? a : b;
  vec2 id = p - gv;
  float hexEdge = max(abs(gv.x), dot(abs(gv), normalize(s)));
  return vec4(gv.x, gv.y, hexEdge, hash21(floor(id * 2.0 + 0.5)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float bass = shapedFft(audioBass) * uAudioGain;
  float med = shapedFft(audioMed) * uAudioGain;
  float high = shapedFft(audioHigh) * uAudioGain;

  float loopAngle = mod(TIME * uSpeed, 8.0) * (TAU / 8.0);
  float diagCoord = dot(uv, vec2(0.70710678, 0.70710678));
  float diagSweep = exp(-pow(sin(diagCoord * 2.4 - loopAngle), 2.0) * 10.0);

  vec4 hexData = hexLatticeFold(uv * uLatticeScale);
  float sparseCell = step(0.58, hexData.w);
  float facetLine = exp(-abs(0.5 - hexData.z) / max(fwidth(hexData.z), 0.004) * 0.9) * sparseCell;

  vec3 accum = vec3(0.0);
  const int RIBBONS = 4;
  for (int i = 0; i < RIBBONS; i++) {
    float fi = float(i);
    float yCurve = sin(uv.x * (2.2 + 0.5 * fi) + loopAngle + fi * 1.4 + med * 1.2) * (0.28 + 0.10 * bass);
    float ripple = 0.04 * high * sin(uv.x * 18.0 - loopAngle * 3.0 + fi);
    float dRibbon = abs(uv.y - (yCurve + ripple + (fi - 1.5) * 0.24));

    float fw = max(fwidth(dRibbon), 0.003);
    float ribbonMask = exp(-dRibbon / fw * 0.52) + 0.4 * exp(-dRibbon * 20.0) * uGlow;
    float fresnel = pow(clamp(1.0 - exp(-dRibbon * 18.0), 0.0, 1.0), 0.7);
    float pathDiff = uFilmThickness * (0.65 + 0.55 * fresnel + 0.35 * diagSweep) + fi * 0.22;

    accum += thinFilmSpectrum(pathDiff) * ribbonMask * (0.75 + 0.65 * diagSweep);
  }

  vec3 hexFilm = thinFilmSpectrum(uFilmThickness * (0.9 + 0.8 * hexData.w + 0.4 * diagSweep));
  accum += hexFilm * facetLine * (0.35 + 0.95 * diagSweep) * uGlow;

  float r = length(uv);
  float centerMask = smoothstep(uCenterGap - 0.02, uCenterGap + 0.06, r);
  float edgeVignette = smoothstep(1.42, 0.58, abs(uv.x));
  vec3 col = accum * centerMask * edgeVignette;

  col = (1.0 - exp(-col * 1.3));
  col = acesApprox(col * 1.4);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = layer3Alpha(col);
  gl_FragColor = vec4(col, alpha);
}
