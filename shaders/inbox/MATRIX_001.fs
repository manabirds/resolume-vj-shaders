/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MATRIX_001: Multi-Layer Parallax Digital Code Rain with 3 falling depth planes of quantized glowing pixel-block glyphs, crisp white leading head sparks, phosphor emerald bloom, subtle CRT scanlines, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MATRIX", "CODE", "CYBERPUNK", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Rain Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uDensity", "LABEL": "Column Density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Phosphor Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.08);
  vec3 col = vec3(0.003, 0.014, 0.006);
  vec3 green = vec3(0.14, 1.48, 0.42);
  vec3 headWhite = vec3(1.38, 1.64, 1.40);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // 3 parallax depth planes of falling pixel-block code columns
  for (int l = 0; l < 3; l++) {
    float lf = float(l);
    float cols = (22.0 + lf * 14.0) * uDensity;
    vec2 g = vec2(p.x * cols, p.y * cols * 0.72);
    float colIdx = floor(g.x);
    float colRnd = hash21(vec2(colIdx, 7.1 + lf * 19.3));

    float spd = (2.8 + colRnd * 3.8 + lf * 1.4) * (1.0 + uAudioBass * 0.35);
    float gy = g.y + t * spd;
    float rowIdx = floor(gy);
    vec2 cellF = abs(fract(vec2(g.x, gy)) - 0.5);

    // Sub-cell quantized glyph block pattern (looks like crisp matrix symbols)
    float subRnd = hash21(vec2(colIdx * 3.1 + floor(g.x * 2.0), rowIdx + floor(t * 4.0 * colRnd)));
    float glyph = smoothstep(0.38, 0.24, max(cellF.x, cellF.y)) * step(0.24, subRnd);

    float drop = fract((g.y + t * spd) * 0.085 + colRnd);
    float tail = pow(1.0 - drop, 2.8);
    float head = smoothstep(0.07, 0.0, drop);
    float w = 1.0 - lf * 0.28;

    col += green * glyph * tail * w * 0.95 * hiBoost;
    col += headWhite * glyph * head * w * 1.25 * hiBoost;
  }

  // Subtle CRT horizontal scanline texture
  col *= 0.90 + 0.10 * sin(gl_FragCoord.y * 1.5 + px * 0.0);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
