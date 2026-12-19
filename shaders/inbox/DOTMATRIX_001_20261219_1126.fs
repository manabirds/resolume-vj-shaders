/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Dot Matrix Wave Field",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float beatFlash = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellF = fract(gridUV) - 0.5;

  vec2 worldPos = cellId / uGridScale;
  float dist = length(worldPos);
  float wave1 = sin(dist * uWaveFreq * 4.0 - loopT * 4.0);
  float wave2 = cos(worldPos.x * 5.0 + worldPos.y * 3.0 + loopT * 2.0);
  float amp = (wave1 + wave2) * 0.25 + 0.5;
  amp = clamp(amp + beatFlash * 0.35, 0.0, 1.0);

  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellF) - radius;
  float aa = fwidth(d) * 1.5;
  float circle = 1.0 - smoothstep(-aa, aa, d);

  vec3 cNormal = mix(vec3(0.0, 0.8, 1.0), vec3(0.85, 0.95, 1.0), amp);
  vec3 cPeak = vec3(1.0, 0.15, 0.65);
  vec3 col = mix(cNormal, cPeak, smoothstep(0.7, 1.0, amp)) * circle;
  col += vec3(circle * beatFlash * 0.8);

  // Hue shift
  col = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + hueShift * 6.283 + col * 3.0) * circle;
  col = col / (col + vec3(1.0));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
