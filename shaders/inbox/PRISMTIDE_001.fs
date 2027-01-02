/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PRISMTIDE_001: Chromatic Aurora Curtain Waves with 7 stacked flowing spectral ribbon layers, razor-bright undulating crests, deep indigo night contrast, full-spectrum Cosine Palette dispersion, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PRISMTIDE", "PSYCHEDELIC", "PRISM", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Wave Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uWaveHeight", "LABEL": "Ribbon Height", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec3 col = vec3(0.006, 0.004, 0.018);
  float hiBoost = 1.0 + uAudioHigh * 0.84;

  // 7 stacked flowing chromatic aurora ribbons
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float baseY = (fi - 3.0) * 0.11;
    float w = sin(uv.x * (3.2 + fi * 0.45) - t * (1.2 + fi * 0.18) + fi * 1.1) * (0.11 + uAudioBass * 0.07) * uWaveHeight
            + cos(uv.x * 6.5 + t * 0.9 - fi) * 0.038;
    float d = abs(uv.y - (baseY + w));
    float core = (1.0 - smoothstep(0.0, px * 2.2, d - 0.003)) * hiBoost;
    float curtain = exp(-max(uv.y - (baseY + w), 0.0) * 7.5) * smoothstep(-0.02, 0.01, uv.y - (baseY + w)) * 0.34;
    float halo = exp(-d * 24.0) * 0.48;
    vec3 rCol = cosPalette(fi / 7.0 + uv.x * 0.25 - t * 0.18, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
    col += rCol * (core * 1.25 + halo + curtain);
  }

  col *= uGlowGain * 0.82;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
