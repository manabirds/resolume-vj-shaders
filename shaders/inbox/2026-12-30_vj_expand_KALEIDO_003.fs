/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Symmetrical Prismatic Kaleidoscope with sharp mirror-folded light ribbons and glowing facets (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "GEOMETRY", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Fold Speed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


const float PI = 3.14159265359;


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;


  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float seg = 8.0;
  float sector = 2.0 * PI / seg;
  a = mod(a + t * 0.18, sector) - sector * 0.5;
  a = abs(a);


  vec2 p = vec2(cos(a), sin(a)) * r * 2.2;
  vec3 col = vec3(0.015, 0.01, 0.032);
  vec3 cyan = vec3(0.08, 0.96, 1.52);
  vec3 pink = vec3(1.50, 0.16, 0.68);
  vec3 gold = vec3(1.46, 0.96, 0.20);


  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    p = abs(p) * rot2(0.55 + t * 0.12 + fi * 0.22) - vec2(0.32 + 0.08 * sin(t + fi), 0.24);
    float d = abs(p.x * 0.8 + p.y * 0.6);
    float ribbon = exp(-d * (14.0 + fi * 3.0));
    float pulse = 0.72 + 0.32 * sin(t * 2.8 - fi * 1.1) + uAudioBass * 0.55;
    vec3 c = i == 0 ? cyan : (i == 1 ? pink : (i == 2 ? gold : cyan));
    col += c * ribbon * pulse * (0.58 + uAudioHigh * 0.4) * uGlowGain;
  }


  col += gold * exp(-r * 5.2) * (0.6 + uAudioBass * 0.7) * uGlowGain;
  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
