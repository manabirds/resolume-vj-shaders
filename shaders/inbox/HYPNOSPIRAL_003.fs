/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HYPNOSPIRAL_003: Tri-Center Psychedelic Moire Interference Lattice with 3 orbiting concentric wave emitters producing hallucinatory shifting petals in UV violet/acid-lime/hot-pink, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HYPNOSPIRAL", "PSYCHEDELIC", "OPART", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Wave Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uFreq", "LABEL": "Moire Freq", "TYPE": "float", "DEFAULT": 48.0, "MIN": 20.0, "MAX": 84.0 },
    { "NAME": "uGlowGain", "LABEL": "UV Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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
  float orbit = 0.26 + 0.08 * sin(t * 0.65) + uAudioBass * 0.08;
  vec2 c1 = vec2(cos(t * 0.55), sin(t * 0.55)) * orbit;
  vec2 c2 = vec2(cos(t * 0.55 + 2.0944), sin(t * 0.55 + 2.0944)) * orbit;
  vec2 c3 = vec2(cos(t * 0.55 + 4.1888), sin(t * 0.55 + 4.1888)) * orbit;

  float f = uFreq * (1.0 + 0.12 * sin(t * 0.35));
  float w1 = sin(length(p - c1) * f - t * 3.8);
  float w2 = sin(length(p - c2) * f - t * 3.2);
  float w3 = sin(length(p - c3) * f - t * 4.4);

  float aa = max(px * 8.0, 0.06);
  float m1 = smoothstep(-aa, aa, w1 * w2);
  float m2 = smoothstep(-aa, aa, w2 * w3);
  float m3 = smoothstep(-aa, aa, w3 * w1);

  vec3 acidLime = vec3(0.32, 1.62, 0.38);
  vec3 hotPink = vec3(1.60, 0.16, 0.86);
  vec3 ultraViolet = vec3(0.76, 0.22, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.86;

  vec3 col = vec3(0.008, 0.004, 0.016);
  col += (acidLime * m1 + hotPink * m2 + ultraViolet * m3) * 0.48 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
