/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Hexagonal-lattice folded Voronoi stained-glass cells with analytical border glow, pseudo-facet shading, and sweeping diagonal luminous phase wave",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

const float TAU = 6.28318530718;

vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

vec2 hexLatticeFold(vec2 uv) {
  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float sector = TAU / 6.0;
  float folded = abs(mod(ang + sector * 0.5, sector) - sector * 0.5);
  vec2 hexP = vec2(cos(folded), sin(folded)) * r;
  return mat2(1.0, -0.57735, 0.0, 1.1547) * hexP;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float midAudio = pow(clamp(max(audioMed, uAudioMid), 0.0, 1.0), 2.5);
  float loop8 = fract(TIME * 0.125 * max(0.25, floor(uSpeed * 2.0 + 0.5) * 0.5));

  vec2 foldedP = hexLatticeFold(uv) * uScale;
  vec2 nCell = floor(foldedP);
  vec2 fCell = fract(foldedP);

  float f1 = 8.0;
  float f2 = 8.0;
  vec2 bestVec = vec2(0.0);
  vec2 bestId = vec2(0.0);

  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 cellCoord = nCell + g;
      vec2 rnd = hash22(cellCoord);
      vec2 jitter = 0.5 + 0.40 * vec2(cos(loop8 * TAU + rnd.x * TAU), sin(loop8 * TAU + rnd.y * TAU));
      vec2 rVec = g + jitter - fCell;
      float d = length(rVec);

      if (d < f1) {
        f2 = f1;
        f1 = d;
        bestVec = rVec;
        bestId = rnd;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }

  float borderDist = max(f2 - f1, 0.0005);
  float borderGlow = uEdgeGlow * (0.045 / (borderDist + 0.018));

  float diagWave = pow(0.5 + 0.5 * sin((uv.x + uv.y) * 4.2 - loop8 * TAU * 2.0), 3.0);
  float sparsityMask = step(0.32, bestId.x);

  vec3 cSapphire = vec3(0.05, 0.22, 0.68);
  vec3 cIndigo = vec3(0.18, 0.10, 0.58);
  vec3 cAmethyst = vec3(0.52, 0.14, 0.66);

  vec3 glassCol = mix(cSapphire, cIndigo, bestId.x);
  glassCol = mix(glassCol, cAmethyst, bestId.y * 0.85);

  vec2 facetDir = normalize(bestVec + vec2(0.0001));
  float facetShade = dot(facetDir, normalize(vec2(0.65, 0.75))) * 0.5 + 0.5;
  float bevel = mix(1.0, (0.45 + 0.85 * facetShade) * (1.15 - f1 * 0.65), clamp(uFacetDepth * 0.55, 0.0, 1.0));
  glassCol *= bevel * (0.65 + 0.55 * sparsityMask);

  vec3 neonCyan = vec3(0.12, 0.92, 1.00);
  vec3 neonMagenta = vec3(1.00, 0.24, 0.78);
  vec3 borderCol = mix(neonCyan, neonMagenta, clamp(diagWave + bestId.y * 0.4, 0.0, 1.0));

  vec3 col = glassCol * (0.85 + midAudio * 1.1 + diagWave * 0.45 * sparsityMask);
  col += borderCol * borderGlow * (0.75 + midAudio * 1.35 + diagWave * 0.6);

  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
