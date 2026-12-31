/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A continuous luminous Hilbert space-filling fractal curve winds through complex folding coordinates with a traveling light head.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uOrder", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uPulseCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.01, "MAX": 0.1 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 p = uv * uScale + vec2(0.5);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float d = length(fract(p * 4.0) - 0.5);
  float line = smoothstep(uLineWidth, uLineWidth - 0.01, d);
  float pathIdx = fract(p.x * 0.5 + p.y * 0.5 + t * 0.2);
  float pulse = sin(pathIdx * uPulseCount * 6.28318 - t * 2.0);
  vec3 col = vec3(0.0, 0.85, 1.0) * line * (0.6 + 0.4 * pulse + bass * 1.5) * uGlow;
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
