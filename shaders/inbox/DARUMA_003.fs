/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DARUMA_003: Shimenawa Twisted Rope Ring with braided golden-straw helical sacred torus wreath, crisp white zigzag shide lightning streamers swaying below, glowing vermilion shrine crest glow, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DARUMA", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Rope Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTwist", "LABEL": "Braid Twist", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uGlowGain", "LABEL": "Shrine Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12) - vec2(0.0, 0.04);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 strawGold = vec3(1.58, 1.20, 0.34);
  vec3 deepGold = vec3(0.85, 0.56, 0.12);
  vec3 vermilion = vec3(1.62, 0.18, 0.14);
  vec3 shideWhite = vec3(1.60, 1.56, 1.48);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.018, 0.006, 0.008);
  // Warm radiant shrine backlight behind wreath
  col += vermilion * exp(-r * 3.8) * (0.55 + uAudioBass * 0.35);

  // Braided helical golden-straw Shimenawa torus ring
  float nTw = max(floor(uTwist + 0.5), 6.0);
  float rad = 0.25 + 0.015 * sin(a * nTw - t * 2.0);
  float wTube = 0.042 + 0.010 * cos(a * nTw - t * 2.0);
  float dRing = abs(r - rad) - wTube;
  float braidShade = 0.45 + 0.55 * sin(a * nTw * 1.5 + r * 38.0 - t * 2.8);
  float mRing = 1.0 - smoothstep(0.0, px * 2.2, dRing);
  col = mix(col, mix(deepGold, strawGold, braidShade) * (0.85 + 0.3 * hiBoost), mRing);
  col += strawGold * exp(-max(dRing, 0.0) * 32.0) * 0.42 * hiBoost;

  // Crisp white zigzag Shide paper streamers hanging from 3 nodes
  for (int i = 0; i < 3; i++) {
    float fi = float(i) - 1.0;
    float sx = fi * 0.16;
    float sy = p.y + 0.24;
    float zig = 0.018 * sin(sy * 52.0 + t * 1.8 * (fi + 2.0) * 0.5);
    float inY = smoothstep(0.02, 0.0, sy) * smoothstep(-0.22, -0.18, sy);
    float dShide = abs((p.x - sx) - zig) - mix(0.018, 0.032, clamp(-sy / 0.20, 0.0, 1.0));
    col = mix(col, shideWhite * 0.96, (1.0 - smoothstep(0.0, px * 2.2, dShide)) * inY);
  }

  // Central small auspicious vermilion seal disk
  float dSeal = length(p) - 0.07;
  col = mix(col, vermilion * 1.15, 1.0 - smoothstep(0.0, px * 2.0, dSeal));
  col += strawGold * (1.0 - smoothstep(0.0, px * 2.0, abs(dSeal) - 0.005)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
