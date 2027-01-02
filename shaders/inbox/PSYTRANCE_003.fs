/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "PSYTRANCE_003: Crossed UV Laser Fan Cage with 3 rotating multi-plane psychedelic laser arrays slicing through neon mist, pulsing central diamond strobe core, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PSYTRANCE", "PSYCHEDELIC", "TRANCE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Laser Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uFanDensity", "LABEL": "Beam Count", "TYPE": "float", "DEFAULT": 10.0, "MIN": 5.0, "MAX": 18.0 },
    { "NAME": "uGlowGain", "LABEL": "Laser Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  vec3 col = vec3(0.008, 0.004, 0.020);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  // 3 rotating UV laser fan emitters arranged on an equilateral ring
  float beams = floor(uFanDensity + 0.5);
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float oa = fi * (2.0 * PI / 3.0) + t * 0.35;
    vec2 em = vec2(cos(oa), sin(oa)) * (0.46 + uAudioBass * 0.06);
    vec2 d = p - em;
    float dist = max(length(d), 0.004);
    float ang = atan(d.y, d.x) + sin(t * (1.1 + fi * 0.4)) * 0.35;
    float fan = abs(sin(ang * beams)) * dist;
    float beamCore = (1.0 - smoothstep(0.0, px * 2.0, fan - 0.0025)) * hiBoost;
    float beamGlow = exp(-max(fan, 0.0) * 32.0);
    vec3 lCol = cosPalette(fi * 0.33 + t * 0.25, vec3(0.58), vec3(0.48), vec3(1.0), vec3(0.0, 0.33, 0.67));
    col += lCol * (beamCore * 1.15 + beamGlow * 0.48) * exp(-dist * 0.85);
  }

  // Pulsing diamond strobe core
  float beat = fract(t * 1.8);
  float dDia = abs(abs(p.x) + abs(p.y) - (0.14 + uAudioBass * 0.06 + exp(-beat * 7.0) * 0.05)) - 0.005;
  col += vec3(1.62, 1.56, 1.68) * ((1.0 - smoothstep(0.0, px * 1.8, dDia)) * 1.2 + exp(-max(dDia, 0.0) * 26.0) * 0.65) * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
