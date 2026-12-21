/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sacred geometry mandala with kaleidoscopic symmetry and wireframe depth.",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= max(scale, 0.1);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;

  float r = length(uv);
  float th = atan(uv.y, uv.x);

  float sym = floor(symmetry + 0.5);
  float sec = 6.2831853 / sym;
  th = mod(th, sec) - 0.5 * sec;
  vec2 p = vec2(cos(th), sin(th)) * r;

  vec3 col = vec3(0.0);
  const int LAYERS = 4;
  for (int i = 0; i < LAYERS; i++) {
    float fi = float(i);
    float rad = 0.12 * (fi + 1.0);
    vec2 cp = p - vec2(rad * cos(t * 0.3 * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0)), 0.0);
    float d = abs(length(cp) - rad * 0.7);
    float lineW = d / max(fwidth(d), 1e-4);
    float stroke = clamp(1.0 - lineW * 0.4, 0.0, 1.0);
    float glow = 0.0018 * specularGlow / max(d * d + 0.0003, 1e-5);
    col += primaryColor.rgb * (stroke + glow);
  }

  float centerGlow = 0.003 / max(r * r * 3.0 + 0.001, 1e-5);
  col += vec3(0.8, 0.95, 1.0) * centerGlow;

  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
