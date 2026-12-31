/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Seasonal: Halloween Haunted Jack-o-Lantern Neon Web & Witching Hour Ember Vortex (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HALLOWEEN", "SEASONAL", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Spooky Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;


  vec3 col = vec3(0.032, 0.008, 0.048);
  vec3 pumpkinOrange = vec3(1.52, 0.56, 0.08);
  vec3 mysticPurple = vec3(0.92, 0.14, 1.48);
  vec3 eerieGreen = vec3(0.24, 1.42, 0.32);


  // Geometric spiderweb lattice
  float spoke = exp(-abs(sin(a * 8.0 + t * 0.1)) * r * 28.0);
  float ringFreq = r * 7.5 - t * 0.65;
  float webWave = abs(fract(ringFreq + 0.18 * sin(a * 8.0)) - 0.5);
  float webRing = exp(-webWave * 24.0) * (1.0 - exp(-r * 3.5));


  col += mysticPurple * (spoke * 0.62 + webRing * 0.78) * (0.85 + uAudioBass * 0.55) * uGlowGain;


  // Floating ember rings
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float phase = fract(t * 0.32 + fi / 3.0);
    float rr = 0.18 + phase * 1.15;
    float ember = exp(-abs(r - rr + 0.04 * sin(a * 6.0 - t * 2.0)) * 24.0) * (1.0 - phase);
    col += (i == 1 ? eerieGreen : pumpkinOrange) * ember * (0.75 + uAudioHigh * 0.65) * uGlowGain;
  }


  col += pumpkinOrange * exp(-r * 3.6) * (0.65 + uAudioBass * 0.75) * uGlowGain;
  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
