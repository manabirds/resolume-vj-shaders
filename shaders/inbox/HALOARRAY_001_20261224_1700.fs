/*{
  "DESCRIPTION": "HALOARRAY v3 - Concentric glowing halo ring array with orbiting solar beads and soft corona bloom",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HALOARRAY", "Geometric", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.3, 0.65)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);

  int count = int(clamp(uCount, 3.0, 12.0));
  for (int i = 0; i < 12; i++) {
    if (i >= count) break;
    float fi = float(i);
    float norm = fi / max(1.0, float(count - 1));
    float rad = 0.09 + norm * 0.52 + 0.025 * sin(t * 1.4 + fi * 1.1);
    vec2 shift = 0.05 * vec2(sin(t * 0.8 + fi * 1.3), cos(t * 0.7 + fi * 1.7));
    float d = abs(length(uv - shift) - rad);

    float ring = exp(-d * 48.0) + exp(-d * 11.0) * 0.28;
    float beadAng = t * (0.8 - norm * 0.45) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0) + fi * 1.2;
    vec2 beadPos = shift + vec2(cos(beadAng), sin(beadAng)) * rad;
    float bead = exp(-length(uv - beadPos) * 24.0) * 1.4;

    col += pal(norm * 0.65 + t * 0.07) * (ring * 0.85 + bead);
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
