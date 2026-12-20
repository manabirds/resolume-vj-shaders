/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Luminous Voronoi Stained-Glass with Faceted Shading",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 st = uv * uScale;
  
  vec2 i_st = floor(st);
  vec2 f_st = fract(st);
  
  float F1 = 8.0, F2 = 8.0;
  vec2 nearestCell = vec2(0.0);
  vec2 nearestPoint = vec2(0.0);
  
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 point = hash2(i_st + neighbor);
      // Periodic seamless motion jitter
      point = 0.5 + 0.45 * vec2(cos(t + point.x * 6.2831853), sin(t + point.y * 6.2831853));
      vec2 diff = neighbor + point - f_st;
      float dist = length(diff);
      
      if (dist < F1) {
        F2 = F1;
        F1 = dist;
        nearestCell = i_st + neighbor;
        nearestPoint = diff;
      } else if (dist < F2) {
        F2 = dist;
      }
    }
  }
  
  float edgeDist = F2 - F1;
  float borderGlow = uEdgeGlow * (0.015 / max(edgeDist, 0.001));
  
  float cellId = hash2(nearestCell).x;
  vec3 cellColor = 0.5 + 0.5 * cos(cellId * 6.28318 + vec3(0.0, 0.6, 1.2) + t * 0.2);
  
  // Facet shading from F1 & center vector
  float facet = clamp(dot(normalize(nearestPoint), vec2(0.707, 0.707)), 0.0, 1.0) * uFacetDepth;
  float audioPulse = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5);
  
  vec3 interior = cellColor * (0.3 + 0.7 * F1) * (1.0 + facet * 0.5);
  vec3 borderCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.8), sin(cellId * 10.0 + t) * 0.5 + 0.5);
  
  vec3 finalCol = interior + borderCol * borderGlow * (1.0 + audioPulse * 1.5);
  gl_FragColor = vec4(finalCol, 1.0);
}
