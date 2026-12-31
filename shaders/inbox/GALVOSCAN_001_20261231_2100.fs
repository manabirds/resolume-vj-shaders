/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated ILDA laser vectors project razor-sharp geometric wings with intense white dwell points at path vertices.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 }, { "NAME": "uDwell", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float sdSegmentDwell(vec2 p, vec2 a, vec2 b, out float dwell) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  dwell = exp(-length(p - a) * 28.0) + exp(-length(p - b) * 28.0);
  return length(pa - ba * h);
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv.x = abs(uv.x);
  float lp = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = lp * 6.2831853;
  vec2 a = vec2(0.05, -0.4);
  vec2 b = vec2(0.3 * uSpread, 0.2 + 0.1 * sin(t));
  vec2 c = vec2(0.1, 0.4);
  float dwell1 = 0.0, dwell2 = 0.0;
  float d1 = sdSegmentDwell(uv, a, b, dwell1);
  float d2 = sdSegmentDwell(uv, b, c, dwell2);
  float line1 = smoothstep(0.008, 0.001, d1);
  float line2 = smoothstep(0.008, 0.001, d2);
  vec3 col = vec3(0.0, 0.8, 1.0) * line1 + vec3(1.0, 0.2, 0.8) * line2;
  col += vec3(1.0) * (dwell1 + dwell2) * uDwell;
  col *= uGlow;
  col = col / (1.0 + col);
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
