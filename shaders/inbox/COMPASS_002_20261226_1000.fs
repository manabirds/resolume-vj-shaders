/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gimballed celestial great-circle rings precess around a tilted polar axis with razor-sharp cardinal compass needles and ecliptic vernier graduations suspended in pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  mat2 rot = mat2(cos(t), -sin(t), sin(t), cos(t));
  vec2 p = rot * uv * uScale;
  float r = length(p);
  float theta = atan(p.y, p.x);
  float ring1 = abs(r - 0.6) / fwidth(r);
  float ring2 = abs(length(p * vec2(1.0, uTilt)) - 0.4) / fwidth(r);
  float ticks = abs(fract(theta * uTicks / 6.2831853) - 0.5);
  float tickMask = smoothstep(0.1, 0.0, ticks) * smoothstep(0.55, 0.65, r);
  vec3 col = vec3(1.0, 0.8, 0.2) * (1.0 - smoothstep(0.0, 0.05, min(ring1, ring2))) * 1.5;
  col += vec3(0.0, 0.9, 1.0) * tickMask;
  float needle = smoothstep(0.02, 0.0, abs(p.x)) * smoothstep(0.7, 0.0, abs(p.y));
  col += vec3(1.0, 1.0, 1.0) * needle * (1.0 + shapedFft(uAudioMid, TIME, 2.0) * 2.0);
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
