/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Stained Glass Voronoi Facets & Neon Edge Glow",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  vec2 tRot = vec2(cos(t), sin(t));

  vec2 st = uv * uScale;
  vec2 i_st = floor(st);
  vec2 f_st = fract(st);

  float f1 = 8.0;
  float f2 = 8.0;
  vec2 minVec = vec2(0.0);
  vec2 minId = vec2(0.0);

  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 rnd = hash2(i_st + neighbor);
      vec2 pos = 0.5 + 0.4 * vec2(cos(t + rnd.x * 6.28318), sin(t + rnd.y * 6.28318));
      vec2 diff = neighbor + pos - f_st;
      float d = length(diff);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        minVec = diff;
        minId = i_st + neighbor;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }

  float borderDist = f2 - f1;
  float edge = 0.015 / (borderDist + 0.015);
  vec3 edgeCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), 0.5 + 0.5 * sin(minId.x + tRot.x));

  vec2 idHash = hash2(minId);
  vec3 cellCol = mix(vec3(0.08, 0.12, 0.45), vec3(0.48, 0.15, 0.65), idHash.x);
  cellCol = mix(cellCol, vec3(0.05, 0.35, 0.55), idHash.y);

  vec2 facetNorm = normalize(minVec + 1e-4);
  float facetLight = clamp(dot(facetNorm, normalize(vec2(tRot.x, tRot.y + 0.5))), 0.0, 1.0) * uFacetDepth;
  cellCol += facetLight * 0.45;

  float midPulse = pow(clamp(uAudioMid > 0.0 ? uAudioMid : audioMed, 0.0, 1.0), 2.5);
  vec3 finalCol = cellCol + edge * edgeCol * uEdgeGlow * (1.0 + 1.2 * midPulse);
  finalCol = finalCol / (finalCol + vec3(1.0));

  gl_FragColor = vec4(finalCol, 1.0);
}
