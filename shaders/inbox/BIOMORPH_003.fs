/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BIOMORPH_003: Fractal Coral Bloom with lush multi-generation branching coral fronds filling the frame, undulating abyssal sway, emerald/magenta bioluminescent veins, blazing golden polyp buds at every tip, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BIOMORPH", "ORGANIC", "DEEPSEA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sway Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBranches", "LABEL": "Coral Arms", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Polyp Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r0 = max(length(p), 0.0005);
  float a0 = atan(p.y, p.x) + t * 0.14;
  float nArms = max(floor(uBranches + 0.5), 4.0);
  float seg = 2.0 * PI / nArms;
  a0 = abs(mod(a0 + seg * 0.5, seg) - seg * 0.5);
  vec2 q = vec2(cos(a0), sin(a0)) * r0;

  // Explicit 3-tier symmetric branching coral frond in world coordinates
  float s1 = 0.07 * sin(t * 1.4) + uAudioBass * 0.06;
  float s2 = 0.09 * sin(t * 1.9 + 1.1) + uAudioBass * 0.08;
  vec2 b0 = vec2(0.0, 0.0);
  vec2 b1 = vec2(0.15, 0.0);
  vec2 d1 = vec2(cos(0.42 + s1), sin(0.42 + s1));
  vec2 b2 = b1 + d1 * 0.14;
  vec2 d2a = vec2(cos(0.86 + s2), sin(0.86 + s2));
  vec2 d2b = vec2(cos(0.08 + s2 * 0.6), sin(0.08 + s2 * 0.6));
  vec2 b3a = b2 + d2a * 0.12;
  vec2 b3b = b2 + d2b * 0.13;
  vec2 b4a = b3a + vec2(cos(1.15 + s2), sin(1.15 + s2)) * 0.08;
  vec2 b4b = b3a + vec2(cos(0.55 - s1), sin(0.55 - s1)) * 0.08;
  vec2 b4c = b3b + vec2(cos(0.28 + s1), sin(0.28 + s1)) * 0.09;
  vec2 b4d = b3b + vec2(cos(-0.22 + s2), sin(-0.22 + s2)) * 0.08;

  float dBranch = sdSeg(q, b0, b1) - 0.011;
  dBranch = min(dBranch, sdSeg(q, b1, b2) - 0.008);
  dBranch = min(dBranch, sdSeg(q, b2, b3a) - 0.006);
  dBranch = min(dBranch, sdSeg(q, b2, b3b) - 0.006);
  dBranch = min(dBranch, sdSeg(q, b3a, b4a) - 0.004);
  dBranch = min(dBranch, sdSeg(q, b3a, b4b) - 0.004);
  dBranch = min(dBranch, sdSeg(q, b3b, b4c) - 0.004);
  dBranch = min(dBranch, sdSeg(q, b3b, b4d) - 0.004);

  float dTip = min(min(length(q - b4a), length(q - b4b)), min(length(q - b4c), length(q - b4d)));
  dTip = min(dTip, min(length(q - b3a), length(q - b3b)));

  vec3 magenta = vec3(1.62, 0.18, 0.90);
  vec3 emerald = vec3(0.14, 1.62, 0.96);
  vec3 gold = vec3(1.62, 1.32, 0.34);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.005, 0.010, 0.022);
  float stem = (1.0 - smoothstep(0.0, max(px * 2.0, 0.003), dBranch)) * 1.15 + exp(-max(dBranch, 0.0) * 42.0) * 0.68;
  float polyp = (1.0 - smoothstep(0.008, 0.018, dTip)) * 1.25 + exp(-dTip * 52.0) * 0.85;
  col += mix(emerald, magenta, smoothstep(0.08, 0.42, r0)) * stem * hiBoost;
  col += gold * polyp * (0.75 + 0.30 * sin(t * 4.0 + r0 * 24.0)) * hiBoost;
  col += emerald * exp(-r0 * 10.0) * (0.75 + uAudioBass * 0.45);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
