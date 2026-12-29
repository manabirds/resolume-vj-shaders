/*{
  "DESCRIPTION": "LIGHTLEAK v3 - Warm anamorphic cinema light leaks with drifting bokeh ribbons and chromatic flare wash",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LIGHTLEAK", "Overlay", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSoftness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.14, 0.36)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float soft = max(0.35, uSoftness);
  vec3 col = vec3(0.0);

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    vec2 center = vec2(
      0.72 * sin(t * (0.45 + fi * 0.11) + fi * 1.9),
      0.38 * cos(t * (0.37 + fi * 0.09) + fi * 2.4)
    );
    vec2 d = uv - center;
    d.x *= 0.55;
    float blob = exp(-dot(d, d) * (4.2 / soft));
    col += pal(fi * 0.17 + t * 0.06) * blob * 0.68;
  }

  float streak = exp(-abs(uv.y - 0.16 * sin(t * 0.7)) * (7.5 / soft))
               * (0.55 + 0.45 * sin(uv.x * 2.6 - t * 1.1));
  col += pal(0.06 + uv.x * 0.22 + t * 0.08) * streak * 0.62;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
