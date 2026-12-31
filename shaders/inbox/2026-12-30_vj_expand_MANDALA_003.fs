/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Sacred Lotus Mandala Geometry with layered counter-rotating petals and luminous chakra rings (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MANDALA", "GEOMETRY", "SACRED", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Spin Speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float t = TIME * uSpeed;


  vec3 col = vec3(0.02, 0.008, 0.038);
  vec3 magenta = vec3(1.48, 0.18, 0.72);
  vec3 gold = vec3(1.48, 0.98, 0.22);
  vec3 cyan = vec3(0.08, 0.92, 1.50);
  vec3 violet = vec3(0.75, 0.18, 1.48);


  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float petals = 6.0 + fi * 4.0;
    float spin = t * (0.24 - fi * 0.04) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0);
    float ringR = 0.16 + fi * 0.165 + 0.045 * cos((a + spin) * petals) + uAudioBass * 0.035;
    float d = abs(r - ringR);
    float glow = exp(-d * (28.0 - fi * 2.5));
    float pulse = 0.78 + 0.28 * sin(t * 3.0 - fi * 0.9) + uAudioHigh * 0.4;
    vec3 c = i == 0 ? gold : (i == 1 ? magenta : (i == 2 ? cyan : (i == 3 ? violet : gold)));
    col += c * glow * pulse * 0.65 * uGlowGain;
  }


  col += gold * exp(-r * 5.0) * (0.7 + uAudioBass * 0.7) * uGlowGain;
  col += magenta * exp(-r * 2.6) * 0.32;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
