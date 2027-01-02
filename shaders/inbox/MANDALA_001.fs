/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MANDALA_001: Seed of Life Neon Sacred Geometry Mandala with overlapping 6-fold and 12-fold luminous circle petals, outer framing rings, cyan/gold/white palette, gentle breathing rotation, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MANDALA", "GEOMETRY", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Breath Speed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uPetalScale", "LABEL": "Flower Scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Sacred Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14) * rot2(t * 0.12) / max(uPetalScale, 0.4);
  float r = max(length(p), 0.0005);

  vec3 col = vec3(0.006, 0.010, 0.024);
  vec3 cyan = vec3(0.10, 1.28, 1.62);
  vec3 gold = vec3(1.58, 1.18, 0.28);
  vec3 whiteHot = vec3(1.54, 1.56, 1.64);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Inner Seed of Life: 1 center + 6 overlapping circles
  float rad = 0.18 + 0.012 * sin(t * 1.4);
  float dSeed = abs(r - rad);
  for (int i = 0; i < 6; i++) {
    float ang = float(i) * (PI / 3.0);
    vec2 c = vec2(cos(ang), sin(ang)) * rad;
    dSeed = min(dSeed, abs(length(p - c) - rad));
  }
  dSeed -= 0.003;
  col += cyan * ((1.0 - smoothstep(0.0, px * 1.8, dSeed)) * 1.15 + exp(-max(dSeed, 0.0) * 32.0) * 0.45) * hiBoost;

  // Outer 12-petal Flower of Life ring
  float dOuterPet = 1e5;
  vec2 rp = p * rot2(-t * 0.18);
  for (int i = 0; i < 12; i++) {
    float ang = float(i) * (PI / 6.0);
    vec2 c = vec2(cos(ang), sin(ang)) * (rad * 1.65);
    dOuterPet = min(dOuterPet, abs(length(rp - c) - rad * 0.65));
  }
  dOuterPet -= 0.0025;
  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dOuterPet)) * 1.05 + exp(-max(dOuterPet, 0.0) * 34.0) * 0.38) * hiBoost;

  // Framing double circle rings
  float dRing = min(abs(r - rad * 2.02) - 0.004, abs(r - rad * 2.32) - 0.0028);
  col += whiteHot * ((1.0 - smoothstep(0.0, px * 1.8, dRing)) + exp(-max(dRing, 0.0) * 30.0) * 0.42) * 0.85 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
