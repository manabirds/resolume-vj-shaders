/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal Gem Facets with Chromatic Dispersion",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.12 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] },
    { "NAME": "causticColor", "TYPE": "color", "DEFAULT": [1.0, 0.3, 0.9, 1.0] }
  ]
}*/
vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  float loopAngle = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  // Faceted Voronoi Cell Field
  vec2 p = uv * facetDensity;
  vec2 ip = floor(p);
  vec2 fp = fract(p);
  
  float minDist = 1.0;
  vec2 minPoint = vec2(0.0);
  
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 pt = hash22(ip + neighbor);
      // Orbiting jitter mapped on loop
      pt = 0.5 + 0.35 * vec2(cos(pt.x * 6.28 + loopAngle), sin(pt.y * 6.28 + loopAngle));
      vec2 diff = neighbor + pt - fp;
      float dist = length(diff);
      if (dist < minDist) {
        minDist = dist;
        minPoint = diff;
      }
    }
  }
  
  // Crystal Facet Normals
  vec3 N = normalize(vec3(-minPoint, 0.6));
  vec3 L = normalize(vec3(cos(loopAngle), sin(loopAngle), 0.8));
  
  // Chromatic Spectral Dispersion on Refraction
  float diffR = max(0.0, dot(reflect(-L, N + vec3(dispersion, 0.0, 0.0)), vec3(0.0, 0.0, 1.0)));
  float diffG = max(0.0, dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)));
  float diffB = max(0.0, dot(reflect(-L, N - vec3(dispersion, 0.0, 0.0)), vec3(0.0, 0.0, 1.0)));
  
  vec3 specDispersion = vec3(pow(diffR, 18.0), pow(diffG, 18.0), pow(diffB, 18.0));
  
  // Sharp Caustic Facet Edges
  float edge = smoothstep(0.08, 0.01, minDist);
  vec3 col = gemColor.rgb * edge * 0.4 + specDispersion * specularGlow * 1.5;
  
  // Glinting Star Burst
  float glint = pow(max(0.0, dot(N, L)), 32.0);
  col += causticColor.rgb * glint * (1.2 + 0.6 * beatPulse);
  
  // Subtle central gem core presence
  col += gemColor.rgb * smoothstep(0.7, 0.0, length(uv)) * 0.25;
  
  if (hueShift > 0.001) {
    col = mix(col, col.brg, hueShift);
  }
  
  col = clamp(col, 0.0, 1.2);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
