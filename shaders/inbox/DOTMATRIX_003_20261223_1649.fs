/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-Aliased LED Dot Matrix Wave Field",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 },
    { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  float lowReact = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.6 + pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4;

  vec2 gridCoord = uv * uGridScale;
  vec2 cellId = floor(gridCoord);
  vec2 f = fract(gridCoord) - 0.5;

  // Sine-wave interference calculation at cell center
  vec2 cPos = cellId / uGridScale;
  float dCenter = length(cPos);
  float w1 = sin(dCenter * uWaveFreq * 6.2831853 - t);
  float w2 = cos(cPos.x * uWaveFreq * 3.1415926 + t * 0.5) * sin(cPos.y * uWaveFreq * 3.1415926 - t * 0.5);
  float amp = clamp(0.5 + 0.5 * (w1 * 0.6 + w2 * 0.4), 0.0, 1.0);
  amp = pow(amp, uDotContrast) * (1.0 + lowReact * 0.5);

  float targetRadius = clamp(amp * 0.45, 0.0, 0.46);
  float dotDist = length(f);
  float aa = max(fwidth(dotDist), 0.02);
  float circle = 1.0 - smoothstep(targetRadius - aa, targetRadius + aa, dotDist);

  // Shading
  vec3 baseCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.85, 0.95, 1.0), amp);
  vec3 peakCol = vec3(1.0, 0.1, 0.65);
  vec3 col = mix(baseCol, peakCol, smoothstep(0.7, 1.1, amp + lowReact * 0.3));
  col *= circle * (0.8 + amp * 1.2);
  col += vec3(1.0) * pow(circle, 4.0) * step(0.85, amp) * 0.8;

  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
