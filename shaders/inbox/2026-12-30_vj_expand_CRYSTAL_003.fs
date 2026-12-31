/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Faceted Prismatic Crystal Lattice with iridescent refraction beams and bright geometric shards (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CRYSTAL", "GEOMETRY", "NEON", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Facet Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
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
  float t = TIME * uSpeed;


  vec3 col = vec3(0.015, 0.012, 0.038);
  vec3 iceCyan = vec3(0.12, 0.96, 1.52);
  vec3 violet = vec3(0.86, 0.18, 1.50);
  vec3 rose = vec3(1.48, 0.28, 0.72);
  vec3 whiteCore = vec3(1.42, 1.48, 1.58);


  // Overlapping rotated crystal facet grids
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    vec2 p = uv * rot2(t * (0.14 + fi * 0.06) + fi * 0.785) * (2.6 + fi * 1.35);
    vec2 q = abs(fract(p) - 0.5);
    float shard = abs(q.x + q.y - 0.5);
    float edge = exp(-shard * (20.0 + fi * 5.0));
    float sheen = 0.55 + 0.45 * sin(p.x * 2.5 - p.y * 2.0 + t * 2.2 + fi) + uAudioHigh * 0.5;


    vec3 fc = mix(iceCyan, violet, fi * 0.32);
    if (i == 2) fc = mix(rose, whiteCore, 0.35);
    col += fc * edge * sheen * (0.48 - fi * 0.07) * uGlowGain;
  }


  // Central diamond crystal core
  vec2 cUv = uv * rot2(t * 0.35);
  float diamond = abs(cUv.x) + abs(cUv.y);
  float coreRing = exp(-abs(diamond - 0.34 - uAudioBass * 0.05) * 24.0);
  col += whiteCore * coreRing * 0.78 * uGlowGain;
  col += iceCyan * exp(-diamond * 3.8) * (0.55 + uAudioBass * 0.65) * uGlowGain;


  col = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(col, 1.0);
}
