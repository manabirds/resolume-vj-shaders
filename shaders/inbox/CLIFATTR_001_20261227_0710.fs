/*{
  "DESCRIPTION": "CLIFATTR v3 - Clifford strange attractor phase field with glowing orbital filament ribbons",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CLIFATTR", "Fractal", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uChaos", "TYPE": "float", "DEFAULT": 1.65, "MIN": 0.8, "MAX": 2.6 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.02, 0.34, 0.7)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * 2.4;

  float a = uChaos + 0.35 * sin(t * 0.5);
  float b = -1.7 + 0.3 * cos(t * 0.43);
  float c = 1.1 + 0.25 * sin(t * 0.61);
  float d = 0.85 + 0.25 * cos(t * 0.55);

  float acc = 0.0;
  float colorSeed = 0.0;
  for (int i = 0; i < 8; i++) {
    vec2 nextP = vec2(sin(a * p.y) + c * cos(a * p.x), sin(b * p.x) + d * cos(b * p.y));
    float stepD = length(nextP - p);
    acc += exp(-abs(stepD - 1.2) * 3.8);
    colorSeed += stepD * 0.09;
    p = nextP;
  }

  float v = acc * 0.24;
  vec3 col = pal(colorSeed + length(uv) * 0.28 + t * 0.07) * (pow(max(0.0, v), 1.5) * 1.45);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
