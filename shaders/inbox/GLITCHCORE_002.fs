/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "GLITCHCORE_002: Pixel-Sort Melting Fault Lines with vertical streaking digital melt dripping through stark black/white/scarlet geometric fault cuts, chromatic jitter, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GLITCHCORE", "GLITCH", "CHAOS", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Melt Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSortLen", "LABEL": "Sort Streak", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Contrast Gain", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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
  float colId = floor(p.x * 78.0);
  float colRnd = hash21(vec2(colId, floor(t * 5.0) * 0.3));
  float colRndStatic = hash21(vec2(colId, 13.7));

  // Vertical pixel-sort streak displacement
  float drip = sin(p.x * 11.0 - t * 2.2) * 0.22 + (colRndStatic - 0.5) * 0.55 * uSortLen;
  float sortMask = smoothstep(0.18, -0.35, p.y - drip - uAudioBass * 0.18);
  float streakGrad = pow(fract((p.y + t * (0.7 + colRndStatic * 1.4)) * 1.6 + colRnd), 2.2);

  // Sharp upper geometric fault line silhouette
  float faultR = length(p - vec2(0.0, 0.12));
  float ring = 1.0 - smoothstep(0.0, px * 2.4, abs(faultR - 0.28) - 0.012);
  float slash = 1.0 - smoothstep(0.0, px * 2.2, abs(p.x * 0.6 + p.y - 0.12) - 0.010);

  vec3 starkWhite = vec3(1.52, 1.52, 1.56);
  vec3 scarlet = vec3(1.62, 0.12, 0.16);
  vec3 cyanErr = vec3(0.10, 1.42, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.010, 0.010, 0.014);
  vec3 sortCol = colRndStatic < 0.22 ? scarlet : (colRndStatic < 0.42 ? cyanErr : starkWhite);
  col += sortCol * sortMask * streakGrad * (0.55 + 0.65 * colRnd) * hiBoost;
  col += starkWhite * (ring + slash) * (1.0 - sortMask * 0.5) * 1.15 * hiBoost;

  // Hard crimson horizontal cut line at fault boundary
  float cutLine = 1.0 - smoothstep(0.0, px * 2.8, abs(p.y - drip - uAudioBass * 0.18) - 0.004);
  col += scarlet * cutLine * 1.45 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
