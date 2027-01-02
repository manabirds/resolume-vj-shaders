/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MADCHAOS_002: Neural Static Lightning Storm with chaotic crackling multi-bolt electric arcs snapping between angular nodes in blinding cyan/white/scarlet, violent radial bass zoom punches, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MADCHAOS", "GLITCH", "CHAOS", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Storm Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uBolts", "LABEL": "Arc Chaos", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uGlowGain", "LABEL": "Arc Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float qt = floor(t * 14.0);

  vec2 p = uv * (1.0 - uAudioBass * 0.22);
  vec3 col = vec3(0.008, 0.004, 0.014);
  vec3 cyanArc = vec3(0.14, 1.44, 1.64);
  vec3 scarletArc = vec3(1.62, 0.12, 0.22);
  vec3 whiteHot = vec3(1.62, 1.62, 1.68);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  // Chaotic multi-angle jagged lightning bolts
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    if (fi >= uBolts) break;
    float rnd = hash21(vec2(fi, qt));
    vec2 bp = (p + vec2((rnd - 0.5) * 0.18, (fract(rnd * 7.1) - 0.5) * 0.12)) * rot2(rnd * PI + fi * 0.55);
    float jag = sin(bp.x * 16.0 + qt * 3.1 + fi) * 0.065
              + sin(bp.x * 41.0 - qt * 5.7 + fi * 2.3) * 0.028
              + (hash21(vec2(floor(bp.x * 26.0), qt + fi)) - 0.5) * 0.035;
    float d = abs(bp.y - jag);
    float core = (1.0 - smoothstep(0.0, px * 1.9, d - 0.002)) * hiBoost;
    float glow = exp(-d * 30.0);
    vec3 bCol = mod(fi, 3.0) < 0.5 ? scarletArc : cyanArc;
    col += (whiteHot * core * 1.2 + bCol * glow * 0.55);
  }

  // Intense brief radial strobe ring on bass hits
  float flash = exp(-fract(t * 2.2) * 10.0) * (0.35 + uAudioBass * 0.65);
  col += whiteHot * exp(-abs(length(p) - 0.30) * 28.0) * flash * 0.75;

  col *= uGlowGain * 0.72;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
