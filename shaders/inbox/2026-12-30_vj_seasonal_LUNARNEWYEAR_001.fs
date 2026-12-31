/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Seasonal: Lunar New Year Golden Dragon Scales & Crimson Imperial Lantern Pulse (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LUNARNEWYEAR", "SEASONAL", "NEO_ASIA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Imperial Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float scalePattern(vec2 p) {
  vec2 q = p;
  q.y -= floor(q.x) * 0.5;
  vec2 f = fract(q) - 0.5;
  return abs(length(f) - 0.42);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;


  vec3 col = vec3(0.06, 0.005, 0.01);
  vec3 crimson = vec3(1.52, 0.08, 0.08);
  vec3 gold = vec3(1.48, 0.98, 0.20);
  vec3 warmWhite = vec3(1.42, 1.28, 0.92);


  // Overlapping golden dragon scale lattice
  vec2 p1 = uv * rot2(0.08 * sin(t * 0.3)) * 5.2 + vec2(0.0, -t * 0.65);
  float d1 = scalePattern(p1);
  float wave = 0.65 + 0.35 * sin(length(uv) * 7.5 - t * 3.2) + uAudioBass * 0.55;
  col += gold * exp(-d1 * 22.0) * wave * 0.65 * uGlowGain;


  vec2 p2 = uv * 3.1 + vec2(sin(t * 0.2) * 0.4, -t * 0.38);
  float d2 = scalePattern(p2);
  col += crimson * exp(-d2 * 16.0) * 0.72 * uGlowGain;


  // Radial auspicious starburst rings
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float rays = pow(0.5 + 0.5 * cos(a * 12.0 + t * 0.8), 6.0);
  col += gold * rays * exp(-r * 2.2) * (0.45 + uAudioHigh * 0.65) * uGlowGain;
  col += warmWhite * exp(-abs(r - 0.42 - uAudioBass * 0.04) * 24.0) * 0.45;
  col += crimson * exp(-r * 3.4) * 0.42;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
