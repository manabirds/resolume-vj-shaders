/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Anti-aliased LED dot-matrix wave field on pure black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGridScale", "TYPE": "float", "DEFAULT": 36.0, "MIN": 16.0, "MAX": 72.0 }, { "NAME": "uWaveFreq", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.8, "MAX": 6.0 }, { "NAME": "uDotContrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec2 gridUV = uv * uGridScale;
  vec2 cellId = floor(gridUV);
  vec2 cellF = fract(gridUV) - 0.5;
  float distFromCenter = length(cellId / uGridScale);
  float wave = sin(distFromCenter * uWaveFreq * 6.2831853 - t);
  float amp = 0.5 + 0.5 * wave + audioBoost * 0.4;
  float radius = clamp(pow(amp, uDotContrast) * 0.45, 0.0, 0.46);
  float d = length(cellF);
  float dotSdf = smoothstep(radius, radius - 0.08, d);
  vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.1, 0.8), amp) * dotSdf * (1.0 + audioBoost);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  col = col / (col + vec3(1.0));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
