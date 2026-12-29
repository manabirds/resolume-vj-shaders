/*{
  "DESCRIPTION": "LASERCROSS v3 - Intersecting angled stage laser cross-grid with hot spark intersection flares",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LASERCROSS", "Laser", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  int count = int(clamp(uCount, 2.0, 10.0));

  float lineA = 0.0;
  float lineB = 0.0;
  for (int i = 0; i < 10; i++) {
    if (i >= count) break;
    float fi = float(i) - float(count - 1) * 0.5;
    float pA = uv.x * 0.78 + uv.y * 0.62 - fi * 0.18 - 0.1 * sin(t * 1.3 + fi);
    float pB = uv.x * 0.78 - uv.y * 0.62 - fi * 0.18 + 0.1 * cos(t * 1.1 - fi);
    lineA += exp(-abs(pA) * 44.0) + exp(-abs(pA) * 10.0) * 0.24;
    lineB += exp(-abs(pB) * 44.0) + exp(-abs(pB) * 10.0) * 0.24;
  }

  float spark = lineA * lineB * 0.55;
  vec3 col = pal(0.54 + t * 0.09 + uv.x * 0.2) * lineA * 0.8
           + pal(0.04 - t * 0.08 + uv.y * 0.2) * lineB * 0.8
           + vec3(1.0, 0.96, 0.92) * spark;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
