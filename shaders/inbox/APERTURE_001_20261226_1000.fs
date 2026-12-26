/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Interlocking beveled optical shutter blades articulate with crisp mechanical recoil around a dark central lens opening, outlining geometric blade seams against deep black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.8, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.9 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 12.0, "MAX": 48.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float r = length(uv) * uScale;
  float theta = atan(uv.y, uv.x);
  float segment = 6.2831853 / uBlades;
  float sector = mod(theta + t, segment) - segment * 0.5;
  float bass = shapedFft(uAudioLow, TIME, 1.0);
  float open = uOpenAmount + bass * 0.15;
  float bladeEdge = abs(sector) - open;
  float bladeLine = smoothstep(0.02, 0.0, abs(bladeEdge)) * smoothstep(0.3, 0.8, r);
  float ticks = abs(fract(theta * uTickDensity / 6.2831853) - 0.5);
  float tickRing = smoothstep(0.05, 0.0, abs(r - 0.7)) * (1.0 - smoothstep(0.1, 0.2, ticks));
  vec3 col = vec3(0.0, 0.8, 1.0) * bladeLine * uGlose * 2.0;
  col += vec3(0.7, 0.9, 1.0) * tickRing * 1.5;
  if(r < 0.35) col *= smoothstep(0.0, 0.35, r);
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
