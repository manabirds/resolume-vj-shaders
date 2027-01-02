/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYFRACTAL_002: Infinite Apollonian Circle-Inversion Fractal with recursive hyperbolic folds, razor rainbow contour shells, obsidian depth gaps, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYFRACTAL", "PSYCHEDELIC", "FRACTAL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Fold Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uFoldScale", "LABEL": "Inversion Gain", "TYPE": "float", "DEFAULT": 1.32, "MIN": 1.05, "MAX": 1.65 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.85 - uAudioBass * 0.28) * rot2(t * 0.12);
  float scale = 1.0;
  float dMin = 1e5;
  float trapC = 0.0;
  float kBase = uFoldScale + 0.08 * sin(t * 0.55) + uAudioBass * 0.06;

  // Recursive Apollonian circle-inversion folding
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    p = -1.0 + 2.0 * fract(0.5 * p + 0.5);
    p *= rot2(0.08 * sin(t * 0.4 + fi));
    float r2 = max(dot(p, p), 0.015);
    float k = kBase / r2;
    p *= k;
    scale *= k;
    float dRing = abs(length(p) - 0.82) / max(scale, 1.0);
    if (dRing < dMin) {
      dMin = dRing;
      trapC = fi / 8.0 + r2 * 0.2;
    }
  }

  vec3 rainbow = cosPalette(trapC * 1.4 - t * 0.28 + length(uv) * 0.5, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
  float hiBoost = 1.0 + uAudioHigh * 0.84;

  float core = (1.0 - smoothstep(0.0, px * 2.2, dMin)) * hiBoost;
  float glow = exp(-max(dMin, 0.0) * 42.0);
  float wide = exp(-max(dMin, 0.0) * 14.0);

  vec3 col = vec3(0.006, 0.004, 0.016);
  col += rainbow * (core * 1.35 + glow * 0.72 + wide * 0.24) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
