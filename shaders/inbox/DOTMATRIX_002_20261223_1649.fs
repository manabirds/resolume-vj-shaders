/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field with dynamic amplitude.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float lowKick = shapeAudio(uAudioLow) * 1.5 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;

  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellFrac = fract(gridUV) - 0.5;

  vec2 cNorm = cellId / uGridScale;
  float distC = length(cNorm);
  float w1 = sin(distC * uWaveFreq * 6.2831853 - loopT * 2.0);
  float w2 = cos((cNorm.x * 2.1 + cNorm.y * 1.7) * uWaveFreq + loopT);
  float noisePart = sin(cellId.x * 0.55 + loopT) * cos(cellId.y * 0.55 - loopT);
  float amp = clamp(0.5 + 0.35 * w1 + 0.15 * w2 + 0.1 * noisePart + lowKick * 0.4, 0.0, 1.0);

  float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellFrac);
  float fw = max(fwidth(d), 0.005);
  float dotShape = smoothstep(dotRadius, dotRadius - fw * 1.5, d);

  vec3 colBase = mix(vec3(0.0, 0.75, 1.0), vec3(0.7, 0.95, 1.0), amp);
  vec3 colPeak = vec3(1.0, 0.15, 0.65);
  vec3 colDot = mix(colBase, colPeak, smoothstep(0.7, 1.0, amp));
  colDot += vec3(1.0) * smoothstep(0.85, 1.0, amp) * (1.0 + lowKick * 1.8);

  vec3 col = colDot * dotShape;
  col = col / (col + vec3(1.0));
  col *= smoothstep(1.3, 0.35, length(uv));

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
