/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MANDALA_003: Emerald Lotus Pulse Mandala with ornate 8-fold and 16-fold overlapping teardrop bloom rings, radiating bead-halo dots, emerald/mint/gold palette, slow hypnotic breath, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MANDALA", "GEOMETRY", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBeadAmt", "LABEL": "Halo Beads", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Lotus Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec3 col = vec3(0.004, 0.018, 0.014);
  vec3 emerald = vec3(0.10, 1.44, 0.78);
  vec3 mint = vec3(0.75, 1.62, 1.18);
  vec3 gold = vec3(1.58, 1.20, 0.30);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Inner 8-fold lotus bloom
  float r1 = 0.14 + 0.08 * pow(abs(sin((a + t * 0.14) * 4.0)), 0.85) + uAudioBass * 0.025;
  float d1 = abs(r - r1) - 0.0045;
  col += mint * ((1.0 - smoothstep(0.0, px * 1.8, d1)) * 1.2 + exp(-max(d1, 0.0) * 30.0) * 0.48) * hiBoost;

  // Outer 16-fold overlapping teardrop bloom
  float r2 = 0.25 + 0.11 * pow(abs(sin((a - t * 0.10) * 8.0)), 0.7) + uAudioBass * 0.03;
  float d2 = abs(r - r2) - 0.004;
  col += emerald * ((1.0 - smoothstep(0.0, px * 1.8, d2)) * 1.15 + exp(-max(d2, 0.0) * 30.0) * 0.46) * hiBoost;

  // Radiating gold halo beads ring (24 beads)
  float beadCount = 24.0;
  float bAng = (floor((a + PI + t * 0.22) / (2.0 * PI) * beadCount) + 0.5) / beadCount * (2.0 * PI) - PI - t * 0.22;
  vec2 bPos = vec2(cos(bAng), sin(bAng)) * 0.41;
  float dBead = length(p - bPos) - 0.016 * (0.65 + 0.35 * sin(t * 2.5 + bAng * 4.0));
  col += gold * ((1.0 - smoothstep(0.0, px * 1.8, dBead)) * 1.2 + exp(-max(dBead, 0.0) * 32.0) * 0.52) * uBeadAmt * hiBoost;

  // Soft center aura
  col += gold * exp(-r * 9.5) * (0.72 + uAudioBass * 0.4);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
