/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Seasonal: Diwali Festival of Lights Sacred Mandala & Marigold Sparkle Ring (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DIWALI", "SEASONAL", "MANDALA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Spin Speed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;


  vec3 col = vec3(0.03, 0.008, 0.045);
  vec3 marigold = vec3(1.50, 0.72, 0.10);
  vec3 saffronGold = vec3(1.48, 1.05, 0.24);
  vec3 magenta = vec3(1.45, 0.14, 0.72);
  vec3 teal = vec3(0.10, 1.25, 1.15);


  // Multi-layered Rangoli Mandala rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float petals = 8.0 + fi * 4.0;
    float spin = t * (0.28 - fi * 0.08) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0);
    float targetR = 0.22 + fi * 0.19 + 0.045 * cos((a + spin) * petals) + uAudioBass * 0.03;
    float d = abs(r - targetR);
    float glow = exp(-d * (28.0 - fi * 3.0));
    float pulse = 0.8 + 0.25 * sin(t * 3.2 - fi * 1.1) + uAudioBass * 0.5;
    vec3 rc = mix(marigold, magenta, fi * 0.32);
    if (i == 2) rc = mix(saffronGold, teal, 0.35);
    col += rc * glow * pulse * uGlowGain * 0.72;
  }


  // Sparkling Diya outer lights
  float sparkAngle = a + t * 0.22;
  float dSpark = abs(sin(sparkAngle * 16.0)) * r;
  float sparkle = exp(-dSpark * 26.0) * exp(-abs(r - 0.65) * 8.0) * (0.6 + uAudioHigh * 0.9);
  col += saffronGold * sparkle * 0.68 * uGlowGain;


  col += saffronGold * exp(-r * 5.2) * (0.75 + uAudioBass * 0.65) * uGlowGain;
  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
