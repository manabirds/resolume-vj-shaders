/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Cyber Japan Asanoha geometric neon lattice with blazing magenta/cyan laser sweeps (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERJAPAN", "NEO_JAPAN", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pattern Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Neon Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float asanoha(vec2 uv) {
  vec2 p = fract(uv) - 0.5;
  vec2 ap = abs(p);
  float d1 = abs(ap.x - ap.y);
  float d2 = min(ap.x, ap.y);
  float d3 = abs(ap.x + ap.y - 0.5);
  return min(min(d1, d2), d3);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  vec2 rUv = uv * rot2(TIME * 0.08 * uSpeed);


  vec3 col = vec3(0.018, 0.008, 0.036);
  vec3 sakuraPink = vec3(1.48, 0.16, 0.68);
  vec3 cyberCyan = vec3(0.08, 0.94, 1.50);
  vec3 gold = vec3(1.42, 0.92, 0.20);


  // Layered Asanoha hemp-leaf neo-Japanese pattern
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float sc = 3.2 + fi * 2.1;
    vec2 p = rUv * sc + vec2(TIME * (0.28 + fi * 0.12) * uSpeed, sin(TIME * 0.3 + fi) * 0.25);
    float d = asanoha(p);
    float line = exp(-d * (22.0 + fi * 8.0));
    float pulse = 0.65 + 0.35 * sin(TIME * 3.0 + length(uv) * 6.0 - fi * 1.4) + uAudioBass * 0.55;
    vec3 lc = mix(sakuraPink, cyberCyan, fi * 0.45);
    col += lc * line * pulse * (0.55 - fi * 0.12) * uGlowGain;
  }


  // Sweeping laser arcs
  float laserA = exp(-abs(uv.y - sin(uv.x * 3.5 + TIME * 2.1 * uSpeed) * 0.24) * 26.0);
  float laserB = exp(-abs(uv.y + cos(uv.x * 2.8 - TIME * 1.8 * uSpeed) * 0.28) * 24.0);
  col += gold * laserA * (0.55 + uAudioHigh * 0.75) * uGlowGain;
  col += cyberCyan * laserB * (0.48 + uAudioBass * 0.65) * uGlowGain;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}