/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Weightless optical ribbons drift gracefully across pitch black, evaluating Airy thin-film path-difference equations per RGB wavelength for crisp spectral interference bands.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float bass = shapedFft(audioBass, TIME, 1.0) * uAudioGain;
  float high = shapedFft(audioHigh, TIME, 3.0) * uAudioGain;
  float ribbonCurve = sin(uv.x * 3.0 + t) * 0.4 + cos(uv.y * 2.0 - t) * 0.3;
  float dist = abs(uv.y - ribbonCurve);
  float pathDiff = (dist * uFilmThickness + bass * 0.2) * 10.0;
  vec3 spectrum = thinFilmSpectrum(pathDiff);
  float envelope = smoothstep(0.4, 0.0, dist) * (1.0 + high * 0.5);
  vec3 col = spectrum * envelope * uGlow * 2.0;
  col *= smoothstep(1.2, 0.8, abs(uv.x));
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = smoothstep(0.02, 0.08, luma);
  gl_FragColor = vec4(col, alpha);
}
