/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dual-layer Z-parallax Apollonian tangent-circle fractal with 3-wavelength RGB chromatic dispersion on pure black",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;
const int ITERS = 8;

float apollonianRing(vec2 p, float foldOff, float invPulse) {
  float scaleAcc = 1.0;
  for (int i = 0; i < ITERS; i++) {
    p = abs(p - floor(p + 0.5)) + foldOff * 0.25;
    float r2 = max(dot(p, p), 0.0001);
    float k = (1.18 + invPulse * 0.14) / r2;
    p *= k;
    scaleAcc *= k;
  }
  float ring = abs(length(p) - 0.52) / max(scaleAcc, 0.0001);
  return ring;
}

vec3 apollonianRGB(vec2 uvLayer, float foldOff, float invPulse, float dispOffset) {
  vec2 shift = normalize(uvLayer + vec2(0.0001, 0.0002)) * dispOffset;
  float dR = apollonianRing(uvLayer + shift, foldOff, invPulse);
  float dG = apollonianRing(uvLayer, foldOff, invPulse);
  float dB = apollonianRing(uvLayer - shift, foldOff, invPulse);

  float gR = uGlow / (dR + uGlow * 0.45);
  float gG = uGlow / (dG + uGlow * 0.45);
  float gB = uGlow / (dB + uGlow * 0.45);
  return vec3(gR, gG, gB);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float bass = pow(clamp(max(audioBass, uAudioLow), 0.0, 1.0), 2.5);
  float loop8 = TIME * (TAU / 8.0);
  float phase = loop8 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5);

  float c0 = cos(phase * 0.5);
  float s0 = sin(phase * 0.5);
  vec2 uvNear = mat2(c0, -s0, s0, c0) * (uv * uScale);

  float c1 = cos(-phase * 0.5 + 0.45);
  float s1 = sin(-phase * 0.5 + 0.45);
  vec2 uvFar = mat2(c1, -s1, s1, c1) * (uv * uScale * 1.48 + vec2(0.18, -0.14));

  float foldAnimated = uFoldOffset + 0.05 * sin(phase);
  vec3 rawNear = apollonianRGB(uvNear, foldAnimated, bass, 0.0045 + bass * 0.006);
  vec3 rawFar = apollonianRGB(uvFar, foldAnimated * 0.7, bass * 0.5, 0.0075);

  float fogFar = exp(-length(uv) * 1.65) * 0.42;
  vec3 cCyan = vec3(0.14, 0.92, 1.00);
  vec3 cGold = vec3(1.00, 0.78, 0.28);
  vec3 cWhite = vec3(0.96, 0.98, 1.00);

  vec3 nearCol = rawNear * mix(cCyan, cGold, clamp(length(uv) * 0.85, 0.0, 1.0));
  nearCol += cWhite * smoothstep(0.9, 1.8, dot(rawNear, vec3(0.333))) * 0.45;

  vec3 farCol = rawFar * mix(vec3(0.10, 0.48, 0.96), cGold, 0.35) * fogFar;

  float centralPulse = exp(-abs(length(uv) - 0.22 * (1.0 + bass * 0.4)) * 32.0) * (0.25 + bass * 1.4);
  vec3 col = (nearCol * 0.42 + farCol * 0.28) * (1.0 + bass * 0.75) + cWhite * centralPulse * 0.35;

  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
