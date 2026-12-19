/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Voronoi Stained Glass",
  "DESCRIPTION": "Luminous stained-glass Voronoi cells with neon borders",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * uSpeed, 8.0) * 0.785398;
  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 i_p = floor(p);
  vec2 f_p = fract(p);

  float f1 = 8.0, f2 = 8.0;
  vec2 nearestCenter = vec2(0.0);
  vec2 nearestCell = vec2(0.0);

  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 rnd = hash2(i_p + neighbor);
      vec2 jitter = vec2(cos(loopT + rnd.x * 6.283), sin(loopT + rnd.y * 6.283)) * 0.35;
      vec2 diff = neighbor + 0.5 + jitter - f_p;
      float d = length(diff);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        nearestCenter = diff;
        nearestCell = i_p + neighbor;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }

  float borderDist = f2 - f1;
  float border = (uEdgeGlow * 0.04) / (borderDist + 0.012);
  vec2 norm = normalize(nearestCenter + 0.001);
  float facet = 0.5 + 0.5 * dot(norm, vec2(0.707, 0.707));
  facet = mix(1.0, facet, uFacetDepth);

  vec2 cellH = hash2(nearestCell);
  vec3 cellColor = 0.5 + 0.5 * cos(vec3(0.0, 1.8, 3.6) + cellH.x * 6.283 + hueShift * 6.283);
  cellColor = mix(vec3(0.05, 0.08, 0.25), cellColor, 0.7);

  vec3 col = cellColor * facet * (1.0 + f1 * 0.5);
  vec3 borderColor = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.6), sin(cellH.y * 6.283) * 0.5 + 0.5);
  col += borderColor * border * (1.0 + midPulse * 1.5);

  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
