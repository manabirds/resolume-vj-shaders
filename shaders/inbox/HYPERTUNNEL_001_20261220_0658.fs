/*{
  "DESCRIPTION": "[Layer4 / Main Loop] High-speed 3D polygonal neon hyper-tunnel with infinite depth gates and audio kick warp.",
  "CREDIT": "VJ Local Generator (HYPERTUNNEL)",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "HYPERTUNNEL", "Layer4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.65, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359
mat2 rot2(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
vec3 cosPal(float t) { return 0.55 + 0.45 * cos(6.28318 * (t + vec3(0.0, 0.33, 0.67))); }
vec3 acesFilm(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float sdPoly(vec2 p, float n) {
  float a = atan(p.y, p.x);
  float r = 2.0 * PI / max(3.0, n);
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  vec3 col = vec3(0.01, 0.01, 0.03);

  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float z = fract(fi / 12.0 - t * 0.32);
    float scale = mix(4.5, 0.12, z);
    vec2 p = rot2(z * uTwist * 2.5 + t * 0.25) * (uv * scale);
    float d = abs(sdPoly(p, floor(uSides + 0.5)) - 0.52);
    float gate = exp(-d * (28.0 - bass * 10.0)) * sin(z * PI);
    vec3 c = cosPal(z * 0.9 + t * 0.15);
    col += c * gate * (0.65 + bass * 1.1);
  }
  col += vec3(0.2, 0.85, 1.0) * (0.015 + bass * 0.025) / (length(uv) + 0.04);
  gl_FragColor = vec4(acesFilm(col), 1.0);
}
