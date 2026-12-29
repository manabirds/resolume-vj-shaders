/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dual-layer Z-parallax Voronoi stained-glass facets with 3-wavelength RGB chromatic dispersion, smooth analytical borders, and depth fog.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22Vor(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

vec4 evalVoronoiLayer(vec2 p, float loopPhase) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float f1 = 8.0;
  float f2 = 8.0;
  vec2 bestVec = vec2(0.0);
  vec2 bestId = vec2(0.0);

  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 cell = n + g;
      vec2 rnd = hash22Vor(cell);
      vec2 jitter = 0.5 + 0.38 * vec2(cos(loopPhase + rnd.x * 6.2831853), sin(loopPhase + rnd.y * 6.2831853));
      vec2 diff = g + jitter - f;
      float d = length(diff);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        bestVec = diff;
        bestId = cell;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }
  return vec4(f1, f2 - f1, bestVec.x, bestVec.y + 0.001 * (bestId.x + bestId.y));
}

vec3 shadeVoronoiGlass(vec2 uv, float scale, float loopPhase, float midDrive) {
  vec4 v = evalVoronoiLayer(uv * scale, loopPhase);
  float f1 = v.x;
  float border = v.y;
  vec2 bVec = v.zw;
  vec2 idHash = hash22Vor(floor(uv * scale + bVec * 0.5));

  vec3 sapphire = vec3(0.05, 0.16, 0.52);
  vec3 indigo = vec3(0.16, 0.08, 0.44);
  vec3 amethyst = vec3(0.52, 0.14, 0.68);
  vec3 cellCol = mix(sapphire, mix(indigo, amethyst, idHash.y), idHash.x);

  float facetShade = clamp(0.5 + 0.5 * dot(normalize(bVec + vec2(0.0001)), normalize(vec2(cos(loopPhase), sin(loopPhase)))), 0.0, 1.0);
  cellCol *= (0.45 + uFacetDepth * (0.45 * facetShade + 0.35 * (1.0 - f1)));

  float edgeGlow = (0.025 * uEdgeGlow) / max(border + 0.012, 0.012);
  vec3 borderCol = mix(vec3(0.08, 0.88, 1.0), vec3(0.95, 0.25, 0.88), 0.5 + 0.5 * sin(idHash.x * 6.2831 + loopPhase));
  return cellCol + borderCol * edgeGlow * (0.75 + 1.2 * midDrive);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopPhase = 6.2831853 * fract(TIME / 8.0) * max(floor(uSpeed * 2.0 + 0.5), 1.0);
  float midDrive = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  vec2 driftBg = vec2(cos(loopPhase) * 0.06, sin(loopPhase) * 0.06);
  vec3 bgLayer = shadeVoronoiGlass(uv + driftBg, uScale * 1.45, loopPhase, midDrive * 0.5);

  vec2 disp = normalize(uv + vec2(0.0001)) * 0.008 * (1.0 + midDrive);
  float fgR = shadeVoronoiGlass(uv + disp, uScale, loopPhase, midDrive).r;
  float fgG = shadeVoronoiGlass(uv, uScale, loopPhase, midDrive).g;
  float fgB = shadeVoronoiGlass(uv - disp, uScale, loopPhase, midDrive).b;
  vec3 fgLayer = vec3(fgR, fgG, fgB);

  float depthFog = exp(-length(uv) * 1.15);
  vec3 col = mix(bgLayer * 0.45, fgLayer, 0.55 + 0.35 * depthFog);
  col = (1.0 - exp(-col * 1.3));
  float alpha = 1.0;
  gl_FragColor = vec4(col, alpha);
}
