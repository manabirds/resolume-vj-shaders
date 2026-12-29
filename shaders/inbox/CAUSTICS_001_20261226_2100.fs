/*{
  "ISFVSN": "2.0",
  "CATEGORIES": ["Caustics", "Source"],
  "DESCRIPTION": "Iterative trigonometric domain warping generates razor-sharp crystal caustic light networks with distinct R/G/B chromatic phase splits rippling across the canvas.",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 5.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 10.0},
    {"NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.15},
    {"NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 3.0},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 2.0 * PI;
  float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  for (int i = 0; i < 3; i++) {
    p += vec2(sin(p.y + t), cos(p.x - t)) * uWarp;
  }

  float cR = 1.0 / (abs(sin(p.x + p.y + uDispersion) * cos(p.x - p.y)) + 0.05);
  float cG = 1.0 / (abs(sin(p.x + p.y) * cos(p.x - p.y)) + 0.05);
  float cB = 1.0 / (abs(sin(p.x + p.y - uDispersion) * cos(p.x - p.y)) + 0.05);

  vec3 col = vec3(cR, cG, cB) * 0.1 * uGlow * (1.0 + kick);
  col = (1.0 - exp(-col * 1.3));

  gl_FragColor = vec4(col, 1.0);
}
