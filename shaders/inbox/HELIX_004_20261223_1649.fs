/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing double-helix strand structure on pure black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uRungFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.014, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  mat2 rot = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 p = rot * uv;
  float y1 = sin(p.x * uTwist + t);
  float y2 = -y1;
  float d1 = abs(p.y - y1);
  float d2 = abs(p.y - y2);
  float strand1 = smoothstep(uGlow, 0.0, d1);
  float strand2 = smoothstep(uGlow, 0.0, d2);
  float rung = step(0.85, abs(fract(p.x * uRungFreq + t * 0.5) - 0.5) * 2.0) * step(p.y, max(y1, y2)) * step(min(y1, y2), p.y);
  vec3 col = vec3(0.0, 0.9, 1.0) * strand1 + vec3(0.0, 1.0, 0.5) * strand2 + vec3(1.0) * rung * 0.8;
  col *= (1.0 + audioBoost);
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma) * smoothstep(1.15, 0.75, abs(uv.x));
  col = col / (col + vec3(1.0));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
