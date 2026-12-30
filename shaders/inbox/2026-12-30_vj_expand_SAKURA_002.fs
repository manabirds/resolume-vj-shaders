/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Hero Expansion: Layer 3 transparent Night Sakura Petal Vortex with glowing pink blossoms and golden pollen trails (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SAKURA", "SAKURAFLOW", "NEO_JAPAN", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Wind Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uDensity", "LABEL": "Petal Density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uGlowGain", "LABEL": "Glow Gain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 }
  ]
}*/


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float hash21(vec2 p) {
  p = fract(p * vec2(173.4, 419.2));
  p += dot(p, p + 27.13);
  return fract(p.x * p.y);
}


float sdPetal(vec2 p, float s) {
  p.x *= 1.45;
  p.y -= abs(p.x) * 0.22;
  return length(p) - s;
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float flow = TIME * (uSpeed + uAudioHigh * 0.75);


  vec3 col = vec3(0.0);
  vec3 pink = vec3(1.48, 0.32, 0.72);
  vec3 softWhite = vec3(1.42, 1.18, 1.32);
  vec3 gold = vec3(1.38, 0.88, 0.24);


  for (int layer = 0; layer < 4; layer++) {
    float lf = float(layer);
    float sc = (3.4 + lf * 1.4) * uDensity;
    vec2 pUv = uv * rot2(-0.18) * sc;
    pUv.x -= flow * (1.35 + lf * 0.42);
    pUv.y += flow * (0.52 + lf * 0.22) + sin(pUv.x * 0.5 + TIME + lf) * 0.28;


    vec2 id = floor(pUv);
    vec2 f = fract(pUv) - 0.5;
    float rnd = hash21(id + lf * 41.7);


    vec2 offset = vec2((rnd - 0.5) * 0.38, (fract(rnd * 7.3) - 0.5) * 0.38);
    vec2 lp = (f - offset) * rot2(TIME * (1.4 + rnd * 2.0) + rnd * 6.2831);


    float d = sdPetal(lp, 0.11 + rnd * 0.06);
    float core = (1.0 - smoothstep(0.0, 0.025, d));
    float glow = exp(-max(d, 0.0) * 15.0) * (0.45 + uAudioHigh * 0.55);


    vec3 pCol = mix(pink, softWhite, smoothstep(0.3, 0.85, rnd));
    if (rnd > 0.86) pCol = mix(pCol, gold, 0.65);


    col += pCol * (core * 1.2 + glow * 0.82) * exp(-lf * 0.22) * uGlowGain;
  }


  col = 1.0 - exp(-col * 1.28);
  float luma = max(col.r, max(col.g, col.b));
  float alpha = smoothstep(0.02, 0.22, luma);


  gl_FragColor = vec4(col, alpha);
}