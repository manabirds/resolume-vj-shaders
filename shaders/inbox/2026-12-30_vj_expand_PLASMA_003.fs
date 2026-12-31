/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Iridescent Plasma Energy Flow with layered harmonic interference waves across full 16:9 canvas (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PLASMA", "ABSTRACT", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Plasma Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uComplexity", "LABEL": "Wave Scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * (2.6 * uComplexity);


  for (int i = 1; i <= 4; i++) {
    float fi = float(i);
    p.x += (0.55 / fi) * sin(fi * p.y + t * (1.1 + fi * 0.2) + uAudioBass * 1.4);
    p.y += (0.55 / fi) * cos(fi * p.x - t * (0.9 + fi * 0.18));
  }


  float v1 = sin(p.x * 1.8 + p.y * 1.4 + t);
  float v2 = cos(length(p) * 2.2 - t * 1.5);
  float ridge = exp(-abs(v1 + v2) * 3.2);


  vec3 cyan = vec3(0.08, 0.96, 1.52);
  vec3 magenta = vec3(1.48, 0.14, 0.78);
  vec3 electricBlue = vec3(0.18, 0.38, 1.48);
  vec3 gold = vec3(1.42, 0.88, 0.22);


  vec3 col = mix(electricBlue, cyan, 0.5 + 0.5 * v1) * 0.42;
  col = mix(col, magenta, 0.5 + 0.5 * v2);
  col += mix(cyan, gold, 0.5 + 0.5 * sin(p.x - p.y)) * ridge * (0.95 + uAudioBass * 0.75) * uGlowGain;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
