/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual Loop] Stained Glass Voronoi Faceted Shading",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float midAudio = shapeAudio(uAudioMid);
  
  vec2 gP = uv * uScale;
  vec2 iG = floor(gP);
  vec2 fG = fract(gP);
  
  float f1 = 8.0, f2 = 8.0;
  vec2 nearestCell = vec2(0.0);
  vec2 nearestVec = vec2(0.0);
  
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 h = hash2(iG + neighbor);
      vec2 jitter = 0.5 + 0.4 * vec2(cos(tLoop + h.x * 6.28318), sin(tLoop + h.y * 6.28318));
      vec2 diff = neighbor + jitter - fG;
      float d = length(diff);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        nearestCell = iG + neighbor;
        nearestVec = diff;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }
  
  // Stained glass border glow
  float borderDist = f2 - f1;
  float borderGlow = (uEdgeGlow * 0.015) / (borderDist + 0.005);
  vec3 edgeCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.2, 0.8), borderDist * 2.0);
  
  // Cell interior color palette & facet shading
  vec2 cellH = hash2(nearestCell);
  vec3 cellColor = 0.5 + 0.5 * cos(6.28318 * (vec3(0.65, 0.75, 0.9) * cellH.x + vec3(0.1, 0.3, 0.5)));
  float facetLight = clamp(dot(normalize(nearestVec + vec2(0.0, 0.3)), vec2(0.707, 0.707)), 0.0, 1.0) * uFacetDepth;
  
  vec3 col = cellColor * (0.35 + 0.65 * facetLight) + edgeCol * borderGlow;
  col += vec3(0.8, 0.9, 1.0) * borderGlow * midAudio * 0.8;
  
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
