/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DARUMA_002: Taiko Festival Shockwave with explosive concentric crimson, gold, and white New Year drum rings radiating outward, rhythmic taiko lace radial spokes, golden spark bursts, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DARUMA", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drum Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uSpokes", "LABEL": "Lace Spokes", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uGlowGain", "LABEL": "Beat Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 crimson = vec3(1.64, 0.14, 0.14);
  vec3 gold = vec3(1.62, 1.24, 0.28);
  vec3 pureWhite = vec3(1.60, 1.56, 1.48);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.022, 0.005, 0.006);

  // Explosive concentric Taiko shockwave rings
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float ph = fract(t * 0.58 + fi / 6.0);
    float rad = mix(0.04, 0.96, ph * ph) * (1.0 + uAudioBass * 0.08);
    float dR = abs(r - rad) - mix(0.006, 0.018, ph);
    float fade = smoothstep(0.0, 0.1, ph) * (1.0 - smoothstep(0.75, 1.0, ph));
    vec3 rc = mod(fi, 3.0) < 1.0 ? crimson : (mod(fi, 3.0) < 2.0 ? gold : pureWhite);
    col += rc * ((1.0 - smoothstep(0.0, px * 2.2, dR)) * 1.15 + exp(-max(dR, 0.0) * 26.0) * 0.52) * fade * hiBoost;
  }

  // Rhythmic zigzag taiko drum-lace spokes
  float nS = max(floor(uSpokes + 0.5), 6.0);
  float lace = abs(sin((a + r * 0.8 * sin(t * 1.6)) * nS));
  float dLace = (1.0 - lace) * 0.16;
  col += gold * (1.0 - smoothstep(0.0, 0.015, dLace)) * smoothstep(0.14, 0.22, r) * smoothstep(0.65, 0.35, r) * 0.58 * hiBoost;

  // Blazing central Mitsudomoe-inspired triple swirl drumhead
  float swirl = smoothstep(0.15, 0.85, sin(a * 3.0 - r * 24.0 - t * 3.2));
  float headMask = 1.0 - smoothstep(0.15, 0.17, r);
  col = mix(col, mix(crimson, pureWhite, swirl), headMask * 0.92);
  col += gold * (1.0 - smoothstep(0.0, px * 2.2, abs(r - 0.165) - 0.006)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
