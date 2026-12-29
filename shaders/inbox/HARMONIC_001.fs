/*{
  "DESCRIPTION": "HARMONIC v3 - Layered standing-wave harmonic chords with luminous interference ribbons",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HARMONIC", "Wave", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uHarmonics", "TYPE": "float", "DEFAULT": 7.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.05, 0.36, 0.7)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int count = int(clamp(uHarmonics, 2.0, 12.0));
  for (int i = 0; i < 12; i++) {
    if (i >= count) break;
    float fi = float(i + 1);
    float env = exp(-uv.x * uv.x * (0.45 + fi * 0.05));
    float y = sin(uv.x * fi * 3.14159 * 0.75 + t * (0.7 + fi * 0.12))
            * cos(t * (0.4 + fi * 0.09) + fi * 0.8) * 0.34 * (0.55 + 0.45 * env);
    float d = abs(uv.y - y);
    float ribbon = exp(-d * 46.0) + exp(-d * 10.0) * 0.28;
    col += pal(fi * 0.11 + uv.x * 0.22 - t * 0.08) * ribbon * (0.95 / sqrt(fi));
  }

  float envWave = sin(uv.x * 6.0 - t * 1.4) * sin(uv.y * 8.0 + t * 1.1);
  col += pal(0.62 + uv.x * 0.25) * pow(max(0.0, envWave), 4.0) * 0.18;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
