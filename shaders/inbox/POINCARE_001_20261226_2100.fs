/*{ "ISFVSN": "2.0", "DESCRIPTION": "A hyperbolic Poincare disc {3,8} tiling generates infinite repeating triangular cells bounded by a polished gold rim, creating a mesmerizing non-Euclidean portal. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.6 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uHueStep", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
vec2 invertCircle(vec2 p, vec2 center, float radius) {
  vec2 d = p - center;
  float r2 = max(dot(d, d), 1e-5);
  return center + d * (radius * radius / r2);
}
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float r = length(uv);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  vec2 p = uv;
  float iterCount = 0.0;
  for (int i = 0; i < 8; i++) {
    if (r > 0.995) break;
    p = invertCircle(p, vec2(0.0), 1.0 + 0.05 * sin(t));
    r = length(p);
    iterCount += 1.0;
  }
  vec3 col = vec3(0.0);
  if (length(uv) < 0.995) {
    vec3 baseColor = 0.5 + 0.5 * cos(6.2831853 * (iterCount * 0.15 * uHueStep + vec3(0.0, 0.33, 0.67)));
    float grid = abs(sin(p.x * 10.0) * cos(p.y * 10.0));
    col = baseColor * (0.5 + 0.5 * grid) * uGlow;
  } else {
    col = vec3(0.9, 0.75, 0.3) * (2.0 - length(uv));
  }
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
