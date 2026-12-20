/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Stained-Glass Faceted Voronoi Cell Field",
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
  float midPulse = pow(clamp(uAudioMid + audioMed * 0.5, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  vec2 n = floor(p);
  vec2 f = fract(p);
  
  float F1 = 8.0;
  float F2 = 8.0;
  vec2 mr = vec2(0.0);
  vec2 cellID = vec2(0.0);
  
  // 3x3 neighborhood search with periodic orbit jitter
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 jitter = 0.5 + 0.4 * vec2(cos(t + o.x * 6.2831853), sin(t + o.y * 6.2831853));
      vec2 r = g + jitter - f;
      float d = dot(r, r);
      if (d < F1) {
        F2 = F1;
        F1 = d;
        mr = r;
        cellID = n + g;
      } else if (d < F2) {
        F2 = d;
      }
    }
  }
  
  F1 = sqrt(F1);
  F2 = sqrt(F2);
  
  // Smooth analytical border distance & reciprocal glow
  float borderDist = F2 - F1;
  float edgeGlow = (0.015 / (borderDist + 0.02)) * uEdgeGlow;
  
  // Cell ID color hash across sapphire, indigo, amethyst
  vec2 idHash = hash2(cellID);
  vec3 baseCell = 0.4 + 0.4 * cos(vec3(0.0, 1.5, 3.0) + idHash.x * 6.2831853);
  
  // Pseudo-facet 3D shading
  vec3 facetNormal = normalize(vec3(-mr, F1 * uFacetDepth + 0.1));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
  float facetShade = clamp(dot(facetNormal, lightDir), 0.15, 1.0);
  
  // Neon border color in cyan-to-magenta
  vec3 borderColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.15, 0.7), sin(t + idHash.y * 6.2831853) * 0.5 + 0.5);
  
  vec3 col = baseCell * facetShade * (0.6 + midPulse * 0.8) + borderColor * edgeGlow;
  
  // Vignette & contrast
  col *= smoothstep(1.3, 0.3, length(uv));
  col = col / (1.0 + col * 0.35);
  
  gl_FragColor = vec4(col, 1.0);
}
