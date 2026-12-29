/*{
  "DESCRIPTION": "AURORA v3 - Layered shimmering aurora borealis curtains with vertical ray modulation and vivid glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["AURORA", "Atmosphere", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.18, 0.48, 0.72)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int layers = int(clamp(uLayers, 2.0, 8.0));
  for (int i = 0; i < 8; i++) {
    if (i >= layers) break;
    float fi = float(i);
    float yCurve = (fi - float(layers - 1) * 0.5) * 0.14
                 + 0.18 * sin(uv.x * (2.1 + fi * 0.35) + t * (0.7 + fi * 0.12) + fi)
                 + 0.07 * cos(uv.x * 5.2 - t * 1.1 + fi * 2.1);
    float dy = uv.y - yCurve;
    float curtain = smoothstep(-0.08, 0.02, dy) * exp(-max(0.0, dy) * (4.8 + fi * 0.5));
    float rays = 0.55 + 0.45 * sin(uv.x * (18.0 + fi * 5.0) + sin(t * 0.9 + fi) * 4.0 + t * 1.5);
    col += pal(0.28 + fi * 0.14 + max(0.0, dy) * 0.8 + t * 0.04) * curtain * rays * 0.72;
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
