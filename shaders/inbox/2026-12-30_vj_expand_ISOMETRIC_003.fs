/*{
  "DESCRIPTION": "ISOMETRIC_003 - Full-bleed isometric cyber monolith city v3 (hero) with cascading wave heights and neon facet rims",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ISOMETRIC", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.98, 0.22, 0.68, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.24, 1.0] }
  ]
}*/


float isoHash(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.5);
  return fract(p.x * p.y);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  // Isometric projection coordinates spanning full 16:9 frame
  vec2 isoP = vec2(uv.x * 0.866025 + uv.y * 1.5, -uv.x * 0.866025 + uv.y * 1.5) * uScale;
  isoP += vec2(t * 0.45, -t * 0.32);


  vec2 cell = floor(isoP);
  vec2 local = fract(isoP);
  float rnd = isoHash(cell);


  // Wave height animation reacting to bass
  float wave = 0.5 + 0.5 * sin(cell.x * 0.75 + cell.y * 0.55 - t * 1.9 + rnd * 6.2831);
  float pulse = 0.75 + 0.55 * uAudioLow;
  float h = (0.28 + 0.72 * wave) * pulse;


  // Diamond top facet and two vertical side facets
  float dEdgeX = min(local.x, 1.0 - local.x);
  float dEdgeY = min(local.y, 1.0 - local.y);
  float borderDist = min(dEdgeX, dEdgeY);


  float topGlow = exp(-borderDist * 14.0);
  float outerHalo = exp(-borderDist * 4.2) * 0.55;
  float diagLine = exp(-abs(local.x - local.y) * 18.0) * 0.65;
  float crossLine = exp(-abs((local.x + local.y) - 1.0) * 18.0) * 0.45;


  // Inner elevation terrace steps
  float stepBand = exp(-abs(fract(borderDist * 3.5 - t * 0.6 + rnd) - 0.5) * 16.0) * 0.48;


  // Color blending by facet orientation and cell hash
  vec3 prismCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(rnd * 6.2831 + t * 0.5));
  vec3 topCol = mix(prismCol, uColorC.rgb, 0.35 + 0.35 * wave);


  vec3 col = vec3(0.0);
  col += topCol * (0.22 + 0.36 * wave) * (local.x * 0.4 + local.y * 0.6);
  col += mix(uColorA.rgb, vec3(1.0), 0.35) * topGlow * (1.25 + 0.65 * uAudioHigh);
  col += prismCol * outerHalo;
  col += uColorC.rgb * (diagLine + crossLine) * (0.65 + 0.55 * uAudioHigh);
  col += uColorB.rgb * stepBand * h;


  // Secondary micro-grid shimmer across the full screen
  vec2 sub = fract(isoP * 2.0) - 0.5;
  float subEdge = min(abs(sub.x), abs(sub.y));
  col += uColorA.rgb * exp(-subEdge * 22.0) * 0.18 * (0.6 + 0.4 * uAudioHigh);


  // Subtle ambient lift so 16:9 corners stay bright and vibrant
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.10;


  col *= uGlow * (0.92 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}