/*{
  "DESCRIPTION": "PHYLLOTAX_001_20261224_1700 - Full-bleed golden-angle Fibonacci phyllotaxis luminous spiral v3 with rippling radial waves and prismatic bloom",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PHYLLOTAX", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.28, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float nArms = max(floor(uDensity + 0.5), 8.0);

  // Dual counter-rotating logarithmic Fibonacci spiral interference (continuous full-bleed field)
  float spiralR = log(max(r, 0.015)) * 2.4 + r * 3.8;
  float arm1 = (ang / 6.2831853 + 0.5) * nArms + spiralR * 1.4 - t * 1.15;
  float arm2 = (ang / 6.2831853 + 0.5) * max(floor(nArms * 0.618034 + 0.5), 5.0) - spiralR * 1.2 + t * 0.85;

  // Intersection lattice creates luminous phyllotaxis floret/gem nodes
  float s1 = abs(fract(arm1) - 0.5);
  float s2 = abs(fract(arm2) - 0.5);
  float dNode = length(vec2(s1, s2));
  float nodeCore = exp(-dNode * 14.0);
  float nodeHalo = exp(-dNode * 4.8) * 0.42;

  // Fine glowing spiral filament web connecting the florets
  float web1 = exp(-s1 * 28.0) * 0.45;
  float web2 = exp(-s2 * 28.0) * 0.35;

  // Outward breathing energy wave lighting up successive golden rings
  float wave = 0.35 + 0.65 * pow(0.5 + 0.5 * sin(r * 10.5 - t * 3.1 + sin(ang * 5.0 + t)), 2.5);
  float sparkle = pow(max(0.0, sin(ang * 13.0 + r * 14.0 - t * 4.0)), 8.0);

  // Subtle luminous center blossom (no black cutout)
  float coreBloom = exp(-r * 10.0) * (0.75 + 0.55 * uAudioLow);

  float colMix = 0.5 + 0.5 * sin(r * 4.2 - t * 0.95 + ang * 2.0);
  vec3 cMain = mix(uColorA.rgb, uColorB.rgb, colMix);

  vec3 col = vec3(0.0);
  col += cMain * (nodeCore * 1.35 + nodeHalo + web1 + web2) * (0.58 + 0.72 * wave);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * (nodeCore * sparkle * 1.25 + coreBloom) * (0.8 + 0.55 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
