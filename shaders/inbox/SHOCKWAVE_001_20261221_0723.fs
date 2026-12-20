/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Concentric Energy Shockwaves [Layer3 / Blend: Add or Screen]",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noiseAng(float a) {
  return sin(a * 12.0) * 0.5 + sin(a * 24.0) * 0.25 + cos(a * 48.0) * 0.125;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float tLoop = mod(TIME * uSpeed, 8.0) * 0.785398;
  float kick = shapeAudio(uAudioLow);

  vec3 col = vec3(0.0);
  float jag = noiseAng(ang) * uJaggedness;

  const int MAX_W = 4;
  for (int i = 0; i < MAX_W; ++i) {
    if (float(i) >= uWaves) continue;
    float phaseShift = float(i) * 0.25;
    float waveProgress = fract(tLoop * 0.159155 + phaseShift);
    float waveRadius = waveProgress * (1.1 + kick * 0.4);

    float dR = abs(r - waveRadius + jag - uDispersion);
    float dG = abs(r - waveRadius + jag);
    float dB = abs(r - waveRadius + jag + uDispersion);

    float atten = (1.0 - waveProgress) * smoothstep(0.0, 0.1, waveProgress);
    float fw = max(fwidth(r), 1e-4);
    float redC = smoothstep(fw * 2.0 + 0.015, 0.0, dR) * atten;
    float greenC = smoothstep(fw * 2.0 + 0.012, 0.0, dG) * atten;
    float blueC = smoothstep(fw * 2.0 + 0.018, 0.0, dB) * atten;

    col.r += (redC * 0.9 + greenC * 0.4) * (1.0 + kick * 1.5);
    col.g += greenC * 1.2 * (1.0 + kick * 1.2);
    col.b += (blueC * 1.4 + greenC * 0.5) * (1.0 + kick * 1.8);
  }

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alphaOut = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alphaOut);
}
