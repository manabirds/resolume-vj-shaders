/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SHOGATSU_002: Mizuhiki Auspicious Knot Flow with braided vermilion, pure-white, and metallic gold ceremonial cords weaving symmetrically across obsidian lacquer, shimmering kinpaku dust, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHOGATSU", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLoops", "LABEL": "Knot Loops", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlowGain", "LABEL": "Cord Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float nL = max(floor(uLoops + 0.5), 2.0);
  vec3 vermilion = vec3(1.62, 0.16, 0.14);
  vec3 pureWhite = vec3(1.58, 1.54, 1.48);
  vec3 gold = vec3(1.62, 1.24, 0.28);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.020, 0.008, 0.010);

  // Braided sinusoidal Mizuhiki cord bundles (vermilion / white / gold)
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float side = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float strand = floor(fi * 0.5);
    float yCurve = 0.24 * sin(p.x * nL * 2.2 * side + t * 1.4 + strand * 0.55) * cos(p.x * 1.8 - t * 0.6);
    float off = (strand - 1.0) * 0.032;
    float d = abs(p.y - (yCurve + off)) - 0.011;
    float mask = 1.0 - smoothstep(0.0, px * 2.2, d);
    float sheen = 0.65 + 0.35 * sin(p.x * 24.0 + t * 4.0 + fi);
    vec3 cCol = strand < 0.5 ? vermilion : (strand < 1.5 ? pureWhite : gold);
    col = mix(col, cCol * (0.85 + 0.35 * sheen) * hiBoost, mask);
    col += cCol * exp(-max(d, 0.0) * 34.0) * 0.28 * hiBoost;
  }

  // Central auspicious ring crest accent
  float r = max(length(p), 0.0005);
  float dRing = abs(r - (0.19 + uAudioBass * 0.025)) - 0.005;
  col += gold * ((1.0 - smoothstep(0.0, px * 2.0, dRing)) * 1.15 + exp(-max(dRing, 0.0) * 36.0) * 0.55) * hiBoost;

  // Shimmering kinpaku specks
  vec2 gp = p * 14.0 + vec2(t * 0.35, -t * 0.22);
  float gh = hash21(floor(gp));
  float dotM = smoothstep(0.14, 0.03, length(fract(gp) - 0.5)) * step(0.84, gh);
  col += gold * dotM * (0.65 + 0.35 * sin(t * 5.0 + gh * 30.0)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
