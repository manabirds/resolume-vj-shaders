/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A hypnotic kaleidoscopic mandala forms an infinite polygonal tunnel of glowing sacred geometry and deep symmetrical perspective.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float segments = 6.0;
  a = mod(a, 6.28318 / segments) - 3.14159 / segments;
  vec2 p = vec2(sin(a), cos(a)) * r;
  float tunnelZ = mod(1.0 / (r + 0.1) - t * 2.0, 10.0);
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float pattern = sin(p.x * uScale * 10.0 + tunnelZ) * cos(p.y * uScale * 10.0 - tunnelZ);
  vec3 col = vec3(0.1, 0.6, 1.0) * abs(pattern) * (1.0 + bass * 2.0) * uGlow;
  col += vec3(0.8, 0.1, 0.9) * smoothstep(0.5, 0.0, r);
  gl_FragColor = vec4(col, 1.0);
}
