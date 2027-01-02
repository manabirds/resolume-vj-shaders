/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYFRACTAL_003: Hyper-Intricate Alien Temple KIFS Fractal with 8-iteration abs-rotate-scale folding, UV blacklight magenta/gold/cyan circuitry lines, pulsing energy nodes, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYFRACTAL", "PSYCHEDELIC", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Morph Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTwist", "LABEL": "Fold Angle", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Temple Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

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

  vec2 p = uv * (1.55 - uAudioBass * 0.24) * rot2(-t * 0.09);
  vec3 col = vec3(0.006, 0.004, 0.018);
  float hiBoost = 1.0 + uAudioHigh * 0.84;

  // 8-iteration Kaleidoscopic IFS alien circuitry
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    p = abs(p);
    if (p.x < p.y) p = p.yx;
    p -= vec2(0.46 + 0.08 * sin(t * 0.45 + fi * 0.6), 0.24 + 0.05 * cos(t * 0.38));
    p *= rot2(uTwist + 0.16 * sin(t * 0.32 + fi * 0.4) + uAudioBass * 0.12);
    p *= 1.24;

    float dLine = min(abs(p.x), abs(p.y));
    float dNode = length(p - vec2(0.18, 0.18)) - 0.045;
    vec3 cLine = cosPalette(fi * 0.16 - t * 0.26 + length(uv) * 0.35, vec3(0.56), vec3(0.48), vec3(1.0), vec3(0.82, 0.15, 0.48));
    float w = exp(-fi * 0.22);
    float core = (1.0 - smoothstep(0.0, max(px * 4.5, 0.014), dLine)) * 0.65;
    float glow = exp(-dLine * 20.0) * 0.42;
    float node = exp(-max(dNode, 0.0) * 26.0) * 0.52;
    col += cLine * (core + glow + node) * w * hiBoost;
  }

  col *= uGlowGain * 0.52;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
