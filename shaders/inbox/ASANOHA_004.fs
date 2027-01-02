/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "ASANOHA_004: Asanoha v4 Acid-Tokyo Neon with UV violet, hot magenta, and electric cyan hemp-leaf lattice flexing with beat-synced wave distortion and RGB chromatic edge shimmer, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ASANOHA", "JAPANESE", "CYBER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Tile Scale", "TYPE": "float", "DEFAULT": 4.4, "MIN": 2.4, "MAX": 8.0 },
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

float asaDist(vec2 p) {
  vec2 ag = abs(fract(p) - 0.5);
  float dEdge = min(0.5 - ag.x, 0.5 - ag.y);
  float dDiag = min(abs(ag.x - ag.y), abs(ag.x + ag.y - 0.5)) * 0.7071;
  float dCross = min(ag.x, ag.y);
  return min(dEdge, min(dDiag, dCross));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float sc = uScale - uAudioBass * 0.42;
  vec2 warp = 0.06 * vec2(sin(uv.y * 8.0 + t * 2.2), cos(uv.x * 8.0 - t * 1.8));
  vec2 p = (uv + warp) * sc;
  float ca = (0.015 + uAudioHigh * 0.045);

  float dR = asaDist(p + vec2(ca, 0.0));
  float dG = asaDist(p);
  float dB = asaDist(p - vec2(ca, 0.0));

  float lw = max(px * sc * 2.1, 0.018);
  vec3 lineRGB = vec3(
    1.0 - smoothstep(0.0, lw, dR - 0.008),
    1.0 - smoothstep(0.0, lw, dG - 0.008),
    1.0 - smoothstep(0.0, lw, dB - 0.008)
  );
  vec3 magenta = vec3(1.64, 0.14, 0.96);
  vec3 cyan = vec3(0.14, 1.54, 1.66);
  float wave = 0.5 + 0.5 * sin(uv.x * 5.0 - uv.y * 4.0 + t * 2.6);
  float hiBoost = 1.0 + uAudioHigh * 0.90;

  vec3 col = vec3(0.014, 0.006, 0.028);
  col += lineRGB * mix(magenta, cyan, wave) * 1.32 * hiBoost;
  col += mix(magenta, cyan, 1.0 - wave) * exp(-dG * 26.0) * 0.48 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
