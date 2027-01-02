/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BIOFLESH_003: Parasitic Spore Tendrils with swaying deep-tissue bioluminescent blood-orange and bone-white filaments radiating from a pulsing dark cavity, translucent floating spore sacs, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BIOFLESH", "HORROR", "ORGANIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sway Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTendrils", "LABEL": "Tendril Count", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uGlowGain", "LABEL": "Spore Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Deep pulsing visceral cavity
  vec3 col = mix(vec3(0.14, 0.015, 0.022), vec3(0.012, 0.004, 0.008), smoothstep(0.08, 0.88, r));
  vec3 bloodOrange = vec3(1.56, 0.32, 0.08);
  vec3 boneWhite = vec3(1.52, 1.42, 1.18);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  // Swaying writhing tendril waves
  float nT = floor(uTendrils + 0.5);
  float sway = sin(r * 9.5 - t * 2.4) * 0.45 + cos(r * 16.0 + t * 1.8) * 0.22;
  float tendWave = abs(sin((a + sway) * nT * 0.5)) * r;
  float thick = 0.012 * (1.0 - smoothstep(0.1, 0.85, r)) + 0.002;
  float core = 1.0 - smoothstep(0.0, px * 2.0, tendWave - thick);
  float glow = exp(-max(tendWave, 0.0) * 26.0);
  col += mix(bloodOrange, boneWhite, smoothstep(0.15, 0.55, r)) * (core * 1.15 + glow * 0.42) * smoothstep(0.06, 0.22, r) * hiBoost;

  // Pulsing spore sacs attached around rim
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float sa = fi * (2.0 * PI / 12.0) + sin(t * 0.8 + fi) * 0.14;
    float sr = 0.26 + 0.18 * hash21(vec2(fi, 5.7)) + 0.03 * sin(t * 2.5 + fi * 2.1);
    vec2 sPos = vec2(cos(sa), sin(sa)) * sr;
    float dSac = length(p - sPos) - (0.022 + 0.012 * uAudioBass);
    col += mix(bloodOrange, boneWhite, 0.55) * ((1.0 - smoothstep(0.0, px * 1.8, dSac)) * 1.15 + exp(-max(dSac, 0.0) * 28.0) * 0.52) * hiBoost;
  }

  col *= smoothstep(0.03, 0.11, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
