/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glowing Truchet tile dual-arc circuits form an endless labyrinth of interconnected pathways carrying bright light pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 grid = uv * uScale;
  vec2 ip = floor(grid);
  vec2 fp = fract(grid) - 0.5;
  float h = fract(sin(dot(ip, vec2(127.1, 311.7))) * 43758.5453);
  if (h > 0.5) fp.x = -fp.x;
  float d1 = abs(length(fp - vec2(0.5, 0.5)) - 0.5);
  float d2 = abs(length(fp + vec2(0.5, 0.5)) - 0.5);
  float d = min(d1, d2);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float line = 1.0 - smoothstep(uLineWidth, uLineWidth + 0.02, d);
  float angle = atan(fp.y, fp.x);
  float pulse = sin(angle * 4.0 - t * 4.0 + h * 6.28);
  vec3 col = vec3(0.0, 0.7, 1.0) * line * (0.5 + 0.5 * pulse + bass * 1.5);
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
