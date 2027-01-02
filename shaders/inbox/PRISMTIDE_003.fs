/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PRISMTIDE_003: Chromatic Shockwave Pool with rapid interfering R/G/B phase-lagged radial rings across a glossy obsidian mirror surface, prismatic interference glints, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PRISMTIDE", "PSYCHEDELIC", "PRISM", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Ripple Speed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uChromaLag", "LABEL": "RGB Phase Lag", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  vec2 o1 = vec2(sin(t * 0.65) * 0.28, cos(t * 0.48) * 0.18);
  vec2 o2 = -o1;
  float d1 = max(length(p - o1), 0.004);
  float d2 = max(length(p - o2), 0.004);

  float freq = 22.0 + uAudioBass * 6.0;
  float lag = (0.35 + uAudioHigh * 0.85) * uChromaLag;

  float wR = sin(d1 * freq - t * 4.2 + lag) + sin(d2 * freq - t * 3.8 - lag);
  float wG = sin(d1 * freq - t * 4.2) + sin(d2 * freq - t * 3.8);
  float wB = sin(d1 * freq - t * 4.2 - lag) + sin(d2 * freq - t * 3.8 + lag);

  float sharp = max(px * 18.0, 0.14);
  float rC = 1.0 - smoothstep(0.0, sharp, abs(wR));
  float gC = 1.0 - smoothstep(0.0, sharp, abs(wG));
  float bC = 1.0 - smoothstep(0.0, sharp, abs(wB));

  float rG = exp(-abs(wR) * 4.5);
  float gG = exp(-abs(wG) * 4.5);
  float bG = exp(-abs(wB) * 4.5);

  float hiBoost = 1.0 + uAudioHigh * 0.85;
  vec3 col = vec3(0.005, 0.004, 0.012);
  col += (vec3(rC, gC, bC) * 1.25 + vec3(rG, gG, bG) * 0.45) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
