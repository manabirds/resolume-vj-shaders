/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multiple interfering ripple sources generate a complex standing-wave lattice quantized onto an anti-aliased diamond pixel grid with pulsing intersection nodes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCellCollapse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapedFft(audioBass, TIME, 0.5) * uAudioGain;
  mat2 rot = mat2(cos(t * 0.2), -sin(t * 0.2), sin(t * 0.2), cos(t * 0.2));
  vec2 p = rot * uv * uScale;
  float wave1 = sin(length(p - vec2(2.0, 2.0)) - t * 3.0);
  float wave2 = sin(length(p + vec2(2.0, -2.0)) - t * 3.0);
  float wave3 = sin(length(p - vec2(-2.0, 2.0)) - t * 3.0);
  float amp = (wave1 + wave2 + wave3) / 3.0;
  float sqAmp = amp * amp * (1.0 + bass);
  vec2 grid = abs(fract(p + 0.5) - 0.5) / fwidth(p);
  float gridLine = min(grid.x, grid.y);
  float gridMask = 1.0 - min(gridLine, 1.0);
  vec3 col = vec3(0.02, 0.6, 0.9) * sqAmp * uGlow;
  col += vec3(0.9, 0.3, 0.8) * gridMask * sqAmp * uCellCollapse;
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  gl_FragColor = vec4(col, clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0));
}
