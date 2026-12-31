/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Flowing silk and opal marble textures merge through two-stage domain warping to create rich pearlescent surface luster.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uWarpDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.5 }, { "NAME": "uSheen", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 p = uv * uScale;
  vec2 tCircle = vec2(cos(t * 0.5), sin(t * 0.5));
  vec2 q = vec2(sin(p.x + tCircle.x), cos(p.y + tCircle.y));
  vec2 r = vec2(sin(p.x + uWarpDepth * q.x - t), cos(p.y + uWarpDepth * q.y + t));
  float f = sin(p.x + r.x * 2.0) * cos(p.y + r.y * 2.0);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = 0.5 + 0.5 * cos(6.28318 * (f * vec3(1.0, 1.1, 1.2) + vec3(0.0, 0.33, 0.67)));
  col *= (1.0 + f * uSheen + bass * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
