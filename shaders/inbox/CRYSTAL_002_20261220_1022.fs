/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Faceted crystal refraction and diamond sparkles for Layer 4.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * uScale;
  vec2 tc = sin(t + p) + cos(t - p);
  float facet = abs(sin(tc.x * 3.1416) * cos(tc.y * 3.1416));
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.0);
  col.r += smoothstep(0.1, 0.9, facet + uDispersion) * 0.8;
  col.g += smoothstep(0.1, 0.9, facet) * 1.0;
  col.b += smoothstep(0.1, 0.9, facet - uDispersion) * 1.2;
  float spark = pow(facet, 8.0) * uSparkle * (1.0 + high * 3.0);
  col += vec3(spark);
  gl_FragColor = vec4(col, 1.0);
}
