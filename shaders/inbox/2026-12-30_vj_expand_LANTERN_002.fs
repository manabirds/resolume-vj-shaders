/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Layer 3 transparent Floating Japanese Paper Lanterns (Chochin) with warm amber candlelight glow and gentle drift (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LANTERN", "NEO_JAPAN", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drift Speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uDensity", "LABEL": "Lantern Density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Candle Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(191.7, 347.3));
  p += dot(p, p + 29.41);
  return fract(p.x * p.y);
}


float sdLantern(vec2 p, float s) {
  vec2 q = p / s;
  q.y *= 0.85;
  return (length(q) - 0.16) * s;
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float rise = TIME * (0.45 * uSpeed);


  vec3 col = vec3(0.0);
  vec3 warmGold = vec3(1.52, 0.92, 0.22);
  vec3 vermilion = vec3(1.48, 0.28, 0.08);
  vec3 coreWhite = vec3(1.55, 1.38, 1.02);


  for (int layer = 0; layer < 4; layer++) {
    float lf = float(layer);
    float sc = (2.6 + lf * 1.15) * uDensity;
    vec2 lUv = uv * sc;
    lUv.y -= rise * (0.85 + lf * 0.35);
    lUv.x += sin(TIME * 0.45 + lf * 1.7 + lUv.y * 0.6) * 0.22;


    vec2 id = floor(lUv);
    vec2 f = fract(lUv) - 0.5;
    float rnd = hash21(id + lf * 31.3);


    vec2 offset = vec2((rnd - 0.5) * 0.42, (fract(rnd * 9.1) - 0.5) * 0.36);
    vec2 lp = f - offset;


    float d = sdLantern(lp, 0.9 + rnd * 0.4);
    float flicker = 0.82 + 0.18 * sin(TIME * (3.5 + rnd * 3.0) + rnd * 6.28) + uAudioBass * 0.38;


    float core = (1.0 - smoothstep(0.0, 0.03, d));
    float aura = exp(-max(d, 0.0) * 9.5);
    float rib = 0.85 + 0.15 * sin(lp.y * 42.0);


    vec3 lCol = mix(vermilion, warmGold, smoothstep(0.25, 0.8, rnd));
    col += mix(lCol * rib, coreWhite, core * 0.55) * (core * 0.95 + aura * 0.58) * flicker * exp(-lf * 0.24) * uGlowGain;
  }


  col = 1.0 - exp(-col * 1.28);
  float luma = max(col.r, max(col.g, col.b));
  float alpha = smoothstep(0.02, 0.2, luma);


  gl_FragColor = vec4(col, alpha);
}
