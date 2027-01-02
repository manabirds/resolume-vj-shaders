/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "ACIDWARP_001: Hyper-Saturated Acid Marble Domain Warp with 3-level nested trigonometric liquid plasma, deep obsidian valleys, electric UV lime/pink/cyan/violet Cosine Palette, razor contour glints, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ACIDWARP", "PSYCHEDELIC", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Melt Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uWarpGain", "LABEL": "Acid Warp", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "UV Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (2.6 - uAudioBass * 0.42);
  vec2 q = p;
  for (int i = 0; i < 4; i++) {
    float fi = float(i) + 1.0;
    q += (0.68 * uWarpGain / fi) * vec2(sin(q.y * fi * 1.35 + t * (0.9 + fi * 0.15)), cos(q.x * fi * 1.25 - t * (0.8 + fi * 0.12)));
  }

  float v = sin(q.x * 1.6 + q.y * 1.1) * cos(q.y * 1.4 - q.x * 0.9 + t * 0.4);
  float bands = 0.5 + 0.5 * sin(v * 7.5 - t * 2.2);
  float contour = 1.0 - smoothstep(0.0, max(px * 12.0, 0.06), abs(sin(v * 7.5 - t * 2.2)));

  vec3 uvCol = cosPalette(v * 0.85 + length(q - p) * 0.18 - t * 0.25, vec3(0.55, 0.50, 0.58), vec3(0.52, 0.52, 0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 hiCol = cosPalette(v * 0.85 + 0.5 - t * 0.25, vec3(0.65), vec3(0.45), vec3(1.0), vec3(0.15, 0.48, 0.82));
  float hiBoost = 1.0 + uAudioHigh * 0.86;

  // High contrast: glowing acid bands over velvet black valleys
  vec3 col = vec3(0.006, 0.003, 0.014);
  col += uvCol * pow(bands, 1.8) * 1.15;
  col += hiCol * contour * 0.95 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
