/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BIOMORPH_001: Bioluminescent Jelly Pulse with translucent glowing cyan/violet umbrella bell, undulating stinging filaments radiating in deep abyssal currents, drifting sparkling plankton motes, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BIOMORPH", "ORGANIC", "DEEPSEA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTentacles", "LABEL": "Filament Count", "TYPE": "float", "DEFAULT": 10.0, "MIN": 6.0, "MAX": 16.0 },
    { "NAME": "uGlowGain", "LABEL": "Bio Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  float pulse = 1.0 + 0.12 * sin(t * 2.2) + uAudioBass * 0.12;
  float nT = max(floor(uTentacles + 0.5), 6.0);
  float waveA = a + 0.28 * sin(r * 14.0 - t * 3.4);
  float filament = pow(abs(sin(waveA * nT * 0.5)), 10.0) * smoothstep(0.10, 0.22, r) * exp(-r * 1.4);

  // Scalloped translucent bell ring
  float bellR = (0.20 + 0.028 * cos(a * nT)) * pulse;
  float dBell = abs(r - bellR) - 0.004;
  float bellFill = (1.0 - smoothstep(0.0, bellR, r)) * 0.35 * (0.5 + 0.5 * cos(r * 26.0 - t * 3.2));

  // Sparkling drifting plankton
  vec2 g = floor((p + vec2(0.0, t * 0.08)) * 18.0);
  vec2 f = fract((p + vec2(0.0, t * 0.08)) * 18.0) - 0.5;
  float h = hash21(g);
  float mote = smoothstep(0.08, 0.01, length(f - (vec2(h, fract(h * 17.3)) - 0.5) * 0.55)) * step(0.84, h);

  vec3 cyan = vec3(0.14, 1.58, 1.62);
  vec3 violet = vec3(0.92, 0.22, 1.62);
  vec3 aqua = vec3(0.55, 1.62, 1.38);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.004, 0.008, 0.022);
  col += mix(cyan, violet, smoothstep(0.15, 0.6, r)) * (filament * 1.35 + bellFill) * hiBoost;
  col += aqua * ((1.0 - smoothstep(0.0, px * 2.0, dBell)) * 1.2 + exp(-max(dBell, 0.0) * 34.0) * 0.65) * hiBoost;
  col += vec3(1.55, 1.62, 1.66) * mote * (0.65 + 0.45 * sin(t * 5.0 + h * 40.0)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
