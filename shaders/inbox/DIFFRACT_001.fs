/*{
  "DESCRIPTION": "DIFFRACT v3 - Multi-slit optical diffraction grating with spectral dispersion beams and shimmer",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DIFFRACT", "Optical", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  int slits = int(clamp(uSlits, 2.0, 9.0));

  float rWave = 0.0, gWave = 0.0, bWave = 0.0;
  for (int i = 0; i < 9; i++) {
    if (i >= slits) break;
    float fi = float(i) - float(slits - 1) * 0.5;
    vec2 src = vec2(fi * 0.22 + sin(t * 0.7 + fi) * 0.08, 0.18 * cos(t * 0.55 + fi * 1.1));
    float d = length(uv - src);
    rWave += sin(d * 34.0 - t * 3.2);
    gWave += sin(d * 37.5 - t * 3.4);
    bWave += sin(d * 41.0 - t * 3.6);
  }

  float norm = 1.0 / max(1.0, float(slits));
  vec3 field = vec3(rWave, gWave, bWave) * norm;
  vec3 col = pow(abs(field), vec3(1.6)) * 1.6;
  float fringe = exp(-abs(field.g) * 6.0) * 0.45;
  col += pal(0.55 + length(uv) * 0.3 - t * 0.07) * fringe;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
