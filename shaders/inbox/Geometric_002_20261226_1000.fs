/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "An endless octagonal sacred-geometry vault plunges toward a luminous vanishing core as counter-rotating mandala ribs and chamfered fractal arches race past the camera.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uDepth", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapedFft(float rawFft, float timeVal, float freqHz) { float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853); return clamp(max(rawFft, idleLfo), 0.0, 1.0); }
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398;
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float a = mod(theta, 0.785398) - 0.392699;
  vec2 p = vec2(sin(a), cos(a)) * r;
  float depth = 1.0 / max(r, 0.05) + t * 2.0;
  float pattern = sin(depth * uScale + p.x * 10.0) * cos(depth * uScale - p.y * 10.0);
  vec3 col = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.0, 0.33, 0.67) + hueShift + depth * 0.1));
  col *= abs(pattern) * uGlow * (1.0 / (r + 0.1));
  col += vec3(0.1, 0.6, 1.0) * smoothstep(0.8, 0.0, r) * (1.0 + audioBass);
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
