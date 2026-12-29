/*{
  "DESCRIPTION": "UKIYOEWAVE v3 - Stylized Great Wave ukiyo-e crests with indigo surges, gold contours, and foaming spray",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["UKIYOEWAVE", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  vec3 deepIndigo = vec3(0.07, 0.22, 0.56);
  vec3 cyanCrest = vec3(0.24, 0.78, 0.96);
  vec3 foam = vec3(0.98, 0.95, 0.86);
  vec3 gold = vec3(1.0, 0.78, 0.3);

  int layers = int(clamp(uLayers, 3.0, 9.0));
  for (int i = 0; i < 9; i++) {
    if (i >= layers) break;
    float fi = float(i);
    float norm = fi / max(1.0, float(layers - 1));
    float yBase = -0.38 + norm * 0.68;
    float curl = 0.14 * sin(uv.x * (3.2 + fi * 0.35) - t * (1.2 + fi * 0.18) + fi * 1.4);
    float peak = 0.08 * pow(max(0.0, sin(uv.x * 2.2 - t * 0.9 + fi * 2.1)), 3.0);
    float yWave = yBase + curl + peak;
    float dy = uv.y - yWave;

    float body = (1.0 - smoothstep(-0.18, 0.02, dy)) * (0.45 + 0.55 * norm);
    float crestLine = exp(-abs(dy) * 34.0);
    float spray = pow(max(0.0, sin(uv.x * 24.0 - t * 4.5 + fi * 3.0)), 6.0) * exp(-abs(dy - 0.03) * 28.0);

    col += mix(deepIndigo, cyanCrest, norm) * body * 0.38
         + mix(foam, gold, norm * 0.45) * (crestLine * 0.92 + spray * 0.8);
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
