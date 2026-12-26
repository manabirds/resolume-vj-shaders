/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Floating optical thin-film interference ribbons evaluate exact RGB path-difference phase shifts to produce shifting iridescent color banding across transparent curved trajectories. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uFilmThickness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 thinFilmSpectrum(float pathDiff) { return 0.5 + 0.5 * cos(6.2831853 * (pathDiff * vec3(1.0, 1.18, 1.42) + vec3(0.0, 0.15, 0.32))); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float wave = sin(uv.x * 4.0 + t + sin(uv.y * 3.0 - t));
  float pathDiff = abs(uv.y - wave * 0.3) * uFilmThickness * 3.0;
  vec3 col = thinFilmSpectrum(pathDiff) * smoothstep(0.4, 0.0, abs(uv.y - wave * 0.3)) * uGlow;
  col = acesApprox(col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
