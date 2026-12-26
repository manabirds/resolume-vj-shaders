/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Two braided luminous ribbons twist diagonally across empty space, linked by glowing depth-attenuated cross-bridges as energy pulses climb along the rotating helical spine.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  mat2 rot = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 p = rot * uv;
  float y1 = sin(p.x * uTwist + t);
  float y2 = -y1;
  float d1 = abs(p.y - y1 * 0.3);
  float d2 = abs(p.y - y2 * 0.3);
  float strand1 = smoothstep(uGlow, 0.0, d1);
  float strand2 = smoothstep(uGlow, 0.0, d2);
  float rung = step(0.85, fract(p.x * uRungFreq + t)) * step(min(y1, y2) * 0.3, p.y) * step(p.y, max(y1, y2) * 0.3);
  vec3 col = vec3(0.0, 0.9, 1.0) * strand1 + vec3(0.0, 1.0, 0.5) * strand2;
  col += vec3(1.0, 1.0, 1.0) * rung * (1.0 + shapedFft(uAudioMid, TIME, 2.0) * 2.0);
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  col = acesApprox(col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
