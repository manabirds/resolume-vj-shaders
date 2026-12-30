/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Interlocking polygonal mandalas fold infinitely inward, generating complex sacred geometric symmetries.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uRot", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float ang = atan(uv.y, uv.x) + t * uRot;
  float r = length(uv) * uScale;
  float a = mod(ang, 1.04719755) - 0.52359877;
  vec2 p = vec2(cos(a), sin(a)) * r;
  vec3 col = vec3(0.0);
  for (int i = 0; i < 5; i++) {
    p = abs(p) - 0.2;
    p *= mat2(cos(0.5), -sin(0.5), sin(0.5), cos(0.5));
    float d = length(p) * exp(-r);
    float pattern = abs(sin(d * 15.0 - t * 2.0 + float(i)));
    float edge = smoothstep(0.05, 0.0, pattern);
    col += primaryColor.rgb * edge * uGlow * (1.0 - float(i) * 0.15);
  }
  col = acesApprox(col + vec3(0.05, 0.02, 0.1));
  gl_FragColor = vec4(col, 1.0);
}
