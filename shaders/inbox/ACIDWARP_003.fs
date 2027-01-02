/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "ACIDWARP_003: Blacklight Contour Lava Art with high-contrast fluorescent ink contour lines warping over deep velvet voids, UV orange/acid-green/ultraviolet neon bands, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ACIDWARP", "PSYCHEDELIC", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Lava Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uContours", "LABEL": "Contour Lines", "TYPE": "float", "DEFAULT": 11.0, "MIN": 5.0, "MAX": 20.0 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (2.2 - uAudioBass * 0.32);
  vec2 q = p;
  for (int i = 0; i < 3; i++) {
    float fi = float(i) + 1.0;
    q += (0.52 / fi) * vec2(sin(q.y * fi * 1.4 - t * 0.8), cos(q.x * fi * 1.3 + t * 0.65));
  }
  float f = sin(q.x * 1.5) * cos(q.y * 1.5) + 0.35 * sin(length(q) * 2.2 - t * 1.5);

  float band = fract(f * uContours * 0.35 - t * 0.35);
  float lineDist = abs(band - 0.5);
  float line = 1.0 - smoothstep(0.06, max(0.06 + px * 16.0, 0.14), lineDist);
  float halo = exp(-lineDist * 14.0);

  // UV blacklight triad: fluorescent orange, acid lime, ultraviolet
  float sel = fract(floor(f * uContours * 0.35 - t * 0.35) * 0.3333);
  vec3 uvOrange = vec3(1.62, 0.42, 0.08);
  vec3 acidGreen = vec3(0.26, 1.62, 0.32);
  vec3 ultraViolet = vec3(0.88, 0.18, 1.62);
  vec3 cLine = sel < 0.33 ? uvOrange : (sel < 0.66 ? acidGreen : ultraViolet);

  float hiBoost = 1.0 + uAudioHigh * 0.86;
  vec3 col = vec3(0.008, 0.003, 0.014);
  col += cLine * (line * 1.32 + halo * 0.42) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
