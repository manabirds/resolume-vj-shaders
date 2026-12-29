/*{
  "DESCRIPTION": "SHODOBRUSH v3 - Sweeping Japanese calligraphy brush arcs with dry-brush kasure texture and gold-vermilion ink",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHODOBRUSH", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uStrokes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  vec3 gold = vec3(1.0, 0.82, 0.34);
  vec3 verm = vec3(0.96, 0.22, 0.2);
  vec3 ivory = vec3(0.96, 0.94, 0.88);

  int count = int(clamp(uStrokes, 2.0, 9.0));
  for (int i = 0; i < 9; i++) {
    if (i >= count) break;
    float fi = float(i);
    float ang = t * (0.28 + 0.08 * fi) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0) + fi * 1.15;
    float cs = cos(ang), sn = sin(ang);
    vec2 p = mat2(cs, -sn, sn, cs) * (uv - vec2(0.14 * sin(fi * 2.1 + t * 0.4), 0.1 * cos(fi * 1.7)));

    float r = length(p);
    float a = atan(p.y, p.x);
    float rad = 0.22 + fi * 0.065;
    float kasure = 0.55 + 0.45 * sin(a * (9.0 + fi * 3.0) + r * 32.0 + t * 1.6);
    float arcMask = smoothstep(-0.2, 0.4, sin(a + fi * 1.8 - t * 0.9));
    float stroke = exp(-abs(r - rad) * (24.0 + 10.0 * kasure)) * arcMask;

    vec3 tint = mod(fi, 3.0) < 1.0 ? ivory : (mod(fi, 3.0) < 2.0 ? gold : verm);
    col += tint * stroke * (0.75 + 0.45 * kasure);
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
