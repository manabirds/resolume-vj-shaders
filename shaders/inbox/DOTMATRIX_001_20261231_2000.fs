/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An anti-aliased LED dot-matrix wave field pulses with undulating interference amplitudes across a pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 }, { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 gridCoord = uv * uGridScale;
  vec2 cellId = floor(gridCoord);
  vec2 cellUv = fract(gridCoord) - 0.5;
  float distFromCenter = length(cellId / uGridScale);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float wave = sin(distFromCenter * uWaveFreq * 6.28318 - t) * 0.5 + 0.5;
  float amp = wave + bass * 0.8;
  float dotRadius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellUv);
  float aa = fwidth(d);
  float dotMask = 1.0 - smoothstep(dotRadius - aa, dotRadius + aa, d);
  vec3 baseColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), smoothstep(0.6, 1.0, amp));
  vec3 col = baseColor * dotMask * (1.0 + bass * 1.5);
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
