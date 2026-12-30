/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Y2K liquid mercury flows organically across the frame, reflecting warped environment maps with intense Fresnel edges.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 p = uv * uScale;
  float h = sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t) + sin(length(p) * 3.0 - t * 2.0);
  vec2 normal = vec2(cos(p.x * 3.0 + t), sin(p.y * 3.0 - t)) * 0.5;
  vec3 n3 = normalize(vec3(normal, 1.0 - uRoughness));
  vec3 ref = reflect(vec3(0.0, 0.0, -1.0), n3);
  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (ref.xyx * uIridescence + vec3(0.0, 0.33, 0.67) + h * 0.2));
  float fresnel = pow(1.0 - max(dot(n3, vec3(0.0, 0.0, 1.0)), 0.0), 3.0);
  col += vec3(0.8, 0.9, 1.0) * fresnel;
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
