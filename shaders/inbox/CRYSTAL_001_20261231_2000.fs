/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Sharp faceted crystal refraction and prismatic diamond sparkles fill the full frame with blinding geometric clarity.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 }, { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 p = uv * uScale;
  p = mat2(cos(t*0.2), -sin(t*0.2), sin(t*0.2), cos(t*0.2)) * p;
  vec2 ip = floor(p);
  vec2 fp = fract(p) - 0.5;
  float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  float h = fract(sin(dot(ip, vec2(12.9898, 78.233))) * 43758.5453);
  vec2 facetCenter = vec2(sin(t + h * 6.28), cos(t * 0.7 + h * 4.1)) * 0.3;
  float d = length(fp - facetCenter);
  float glint = pow(max(0.0, 1.0 - d * 2.0), 4.0) * uSparkle * (1.0 + high * 3.0);
  vec3 col = vec3(0.05, 0.1, 0.2) + vec3(
    sin(h * 6.28 + uDispersion),
    sin(h * 6.28),
    sin(h * 6.28 - uDispersion)
  ) * 0.5 + 0.5;
  col *= glint;
  col += vec3(1.0) * pow(max(0.0, 1.0 - length(uv) * 1.5), 2.0) * 0.2;
  gl_FragColor = vec4(col, 1.0);
}
