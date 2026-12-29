/*{
  "DESCRIPTION": "STROBEBAR v3 - Choreographed club LED strobe bar matrix with rhythmic chase sweeps and bloom trails",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["STROBEBAR", "Stage", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRows", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.3, 0.66)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int rows = int(clamp(uRows, 3.0, 14.0));
  for (int i = 0; i < 14; i++) {
    if (i >= rows) break;
    float fi = float(i);
    float norm = fi / max(1.0, float(rows - 1));
    float y = (norm - 0.5) * 0.92;
    float dy = abs(uv.y - y);

    float chase = 0.5 + 0.5 * sin(uv.x * 3.8 + t * (2.6 + norm * 1.4) + fi * 1.25);
    float strobe = pow(max(0.0, 0.5 + 0.5 * sin(t * 6.0 + fi * 1.9)), 2.5);
    float bar = exp(-dy * 46.0) + exp(-dy * 10.5) * 0.3;
    float seg = 0.35 + 0.65 * pow(max(0.0, sin(uv.x * 16.0 - t * 4.0 + fi)), 2.0);
    col += pal(norm * 0.62 + t * 0.08 + uv.x * 0.14) * bar * (0.45 + 0.95 * chase) * (0.55 + 0.65 * strobe) * seg;
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
