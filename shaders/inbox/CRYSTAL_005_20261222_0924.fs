/*{ "ISFVSN": "2.0", "CREDIT": "VJ Shader", "CATEGORIES": [ "Crystal" ], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * uScale;
  p += vec2(cos(t), sin(t)) * 0.2;
  vec2 gv = fract(p) - 0.5;
  float d = length(gv);
  float facet = sin(gv.x * 10.0 + t) * cos(gv.y * 10.0 - t);
  float audioVal = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float sparkle = pow(clamp(facet, 0.0, 1.0), 4.0) * uSparkle * (1.0 + audioVal * 2.0);
  vec3 col = vec3(0.0);
  col.r += sin(facet + uDispersion * 10.0) * 0.5 + 0.5;
  col.g += cos(facet) * 0.5 + 0.5;
  col.b += sin(facet - uDispersion * 10.0) * 0.5 + 0.5;
  col *= sparkle;
  col += vec3(0.02, 0.05, 0.1);
  gl_FragColor = vec4(col, 1.0);
}
