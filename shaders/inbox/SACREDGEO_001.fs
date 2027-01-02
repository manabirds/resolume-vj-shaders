/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SACREDGEO_001: Metatron Cube Laser Array with 13-node Fruit of Life circles connected by razor-sharp golden/indigo sacred vectors, rotating hexagonal seal, breathing audio scale, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SACREDGEO", "SACRED", "GEOMETRIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Seal Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLineWeight", "LABEL": "Beam Width", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdSeg(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 0.0001), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14) * rot2(t * 0.16);
  float rUnit = 0.145 + uAudioBass * 0.015;
  float lw = 0.0022 * uLineWeight;
  vec3 gold = vec3(1.60, 1.24, 0.34);
  vec3 indigo = vec3(0.42, 0.36, 1.62);
  vec3 whiteHot = vec3(1.58, 1.54, 1.42);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.008, 0.006, 0.022);
  float dCircles = abs(length(p) - rUnit * 0.52);
  float dLines = 1e5;

  // Inner ring (6 nodes) + Outer ring (6 nodes)
  for (int i = 0; i < 6; i++) {
    float a1 = float(i) * (PI / 3.0);
    float a2 = float(i + 1) * (PI / 3.0);
    float a3 = float(i + 2) * (PI / 3.0);
    vec2 nIn1 = vec2(cos(a1), sin(a1)) * rUnit;
    vec2 nIn2 = vec2(cos(a2), sin(a2)) * rUnit;
    vec2 nOut1 = vec2(cos(a1), sin(a1)) * (rUnit * 2.0);
    vec2 nOut2 = vec2(cos(a2), sin(a2)) * (rUnit * 2.0);
    vec2 nOut3 = vec2(cos(a3), sin(a3)) * (rUnit * 2.0);

    dCircles = min(dCircles, abs(length(p - nIn1) - rUnit * 0.52));
    dCircles = min(dCircles, abs(length(p - nOut1) - rUnit * 0.52));
    dLines = min(dLines, sdSeg(p, nOut1, nOut2));
    dLines = min(dLines, sdSeg(p, nOut1, nOut3));
    dLines = min(dLines, sdSeg(p, nIn1, nIn2));
    dLines = min(dLines, sdSeg(p, vec2(0.0), nOut1));
  }

  float dOuter = abs(length(p) - rUnit * 2.52);
  col += indigo * (exp(-dCircles * 34.0) * 0.72 + (1.0 - smoothstep(0.0, px * 1.8, dCircles - lw)) * 0.85) * hiBoost;
  col += gold * (exp(-dLines * 38.0) * 0.85 + (1.0 - smoothstep(0.0, px * 1.6, dLines - lw)) * 1.15) * hiBoost;
  col += whiteHot * (1.0 - smoothstep(0.0, px * 1.8, dOuter - lw * 1.2)) * 0.9 * hiBoost;
  col += whiteHot * exp(-length(p) * 16.0) * (0.8 + uAudioBass * 0.5);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
