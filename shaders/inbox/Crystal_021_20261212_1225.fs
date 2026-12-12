/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling prismatic crystal diamond facets with Voronoi gradients and chromatic dispersion.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "specularSpike", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.65, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 p, vec2 cT) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minP = vec2(0.0);
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 o = hash2(i + neighbor);
      o = 0.5 + 0.4 * sin(cT.x * 2.0 + 6.2831853 * o);
      vec2 diff = neighbor + o - f;
      float d = length(diff);
      if (d < minDist) {
        minDist = d;
        minP = diff;
      }
    }
  }
  return vec3(minDist, minP);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 cT = vec2(cos(t), sin(t));
  float beatFlash = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.2 + audioBass * 0.6);

  vec2 p = uv * facetScale;
  vec3 v = voronoiFacets(p, cT);

  // Facet analytical normal from Voronoi cell offset vector
  vec3 n = normalize(vec3(v.y, v.z, 0.45));
  vec3 lDir = normalize(vec3(cos(t * 0.7), sin(t * 0.7), 0.75));
  vec3 view = normalize(vec3(-uv * 0.4, 1.0));
  vec3 ref = reflect(-view, n);

  // Chromatic dispersion refraction through gem facets
  float dispAmt = 0.35 * dispersion;
  vec3 rCol = 0.5 + 0.5 * sin(ref * 4.0 + vec3(0.0, 1.2, 2.4) + hueShift * 6.28 + dispAmt);
  vec3 gCol = 0.5 + 0.5 * sin(ref * 4.0 + vec3(1.2, 2.4, 3.6) + hueShift * 6.28);
  vec3 bCol = 0.5 + 0.5 * sin(ref * 4.0 + vec3(2.4, 3.6, 4.8) + hueShift * 6.28 - dispAmt);
  vec3 spectral = vec3(rCol.r, gCol.g, bCol.b);

  // Sharp facet specular glimmer & caustic edges
  float spec = pow(max(dot(ref, lDir), 0.0), 36.0) * specularSpike;
  float causticEdge = smoothstep(0.04, 0.0, abs(v.x - 0.5));

  vec3 col = gemColor.rgb * spectral * 0.8 + spec * vec3(1.0, 0.95, 0.9) + causticEdge * 0.6;
  col += spectral * (0.015 / (length(uv) + 0.1)) * beatFlash;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
