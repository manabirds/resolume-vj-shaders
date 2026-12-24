/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 45-degree isometric acoustic interference wave mesh with micro crosshairs.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float midReact = shapeAudio(uAudioMid) * 1.8 + beatPulse * 0.4;
  float totalAmp = uAmplitude * (1.0 + midReact);

  mat2 rot45 = mat2(0.70710678, -0.70710678, 0.70710678, 0.70710678);
  vec2 p = rot45 * uv * uScale;

  float wave = 0.0;
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float freq = 0.8 + fi * 0.35;
    float phaseOff = fi * 0.52359877 + loopT;
    wave += sin(p.x * freq + phaseOff) * cos(p.y * freq * 0.8 - phaseOff * 0.9);
  }
  wave = (wave / 12.0) * totalAmp;

  vec2 gridCoord = fract(p + vec2(wave)) - 0.5;
  vec2 gridDist = abs(gridCoord);
  float lineDist = min(gridDist.x, gridDist.y);
  float lineAA = abs(lineDist) / max(fwidth(lineDist), 1e-4);
  float lineMask = exp(-lineAA * 1.2);

  float crossDist = min(max(gridDist.x - uNodeSize, gridDist.y - uNodeSize * 0.2),
                        max(gridDist.y - uNodeSize, gridDist.x - uNodeSize * 0.2));
  float crossAA = abs(crossDist) / max(fwidth(crossDist), 1e-4);
  float crossMask = clamp(1.0 - crossAA * 2.0, 0.0, 1.0);

  vec3 colCyan = vec3(0.0, 0.85, 1.0);
  vec3 colIce  = vec3(0.65, 0.85, 1.0);
  vec3 colWhite = vec3(1.0, 1.0, 1.0);

  vec3 col = mix(colCyan, colIce, clamp(wave * 3.0 + 0.5, 0.0, 1.0)) * lineMask * 1.2;
  col += colWhite * crossMask * (1.6 + midReact * 1.0);

  float edgeFade = smoothstep(1.3, 0.4, length(uv));
  col *= edgeFade;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
