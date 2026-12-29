/*{
  "DESCRIPTION": "SILKWAVE v3 - Flowing luminous silk ribbon sheets with iridescent sheen and layered wave undulation",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SILKWAVE", "Flow", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.05, 0.35, 0.68)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int waves = int(clamp(uWaves, 3.0, 10.0));
  for (int i = 0; i < 10; i++) {
    if (i >= waves) break;
    float fi = float(i);
    float norm = fi / max(1.0, float(waves - 1));
    float y = (norm - 0.5) * 0.72
            + 0.16 * sin(uv.x * (2.6 + norm * 2.2) + t * (0.9 + norm * 0.45) + fi)
            + 0.07 * cos(uv.x * 5.5 - t * 1.3 + fi * 1.7);
    float d = abs(uv.y - y);
    float silk = exp(-d * 18.0) * 0.55 + exp(-d * 52.0) * 0.95;
    float sheen = 0.65 + 0.35 * sin(uv.x * 4.0 + y * 5.0 - t * 1.4);
    col += pal(norm * 0.58 + uv.x * 0.18 + t * 0.06) * silk * sheen;
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
