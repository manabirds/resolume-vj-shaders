/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 15.0 },
    { "NAME": "dispersionSpread", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "specularGlint", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "gemstoneHue", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "centerScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

// Analytical 2D Voronoi facet normals & edge computation
vec3 voronoiCrystal(vec2 p, float tCycle) {
  vec2 g = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minPt = vec2(0.0);

  for(int y = -1; y <= 1; y++) {
    for(int x = -1; x <= 1; x++) {
      vec2 lattice = vec2(float(x), float(y));
      vec2 rndOffset = hash22(g + lattice);
      vec2 pt = lattice + 0.5 + 0.4 * sin(tCycle + rndOffset * 6.2831);
      float d = length(f - pt);
      if(d < minDist) {
        minDist = d;
        minPt = pt;
      }
    }
  }
  // Return distance and facet normal vector
  return vec3(minDist, normalize(f - minPt));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= centerScale;
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float tCycle = tLoop * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);

  // Facet field
  vec3 v = voronoiCrystal(uv * facetCount, tCycle);
  float edge = smoothstep(0.02, 0.08, v.x);
  vec2 facetNorm = v.yz;

  // Moving prismatic spotlight
  vec3 lightDir = normalize(vec3(cos(tCycle) * 0.7, sin(tCycle) * 0.7, 0.8));
  vec3 surfNorm = normalize(vec3(facetNorm * 0.6, 1.0));
  
  // Prismatic chromatic dispersion (RGB refraction split)
  float split = dispersionSpread * (1.0 + beat);
  float rRefract = max(dot(surfNorm, lightDir + vec3(split, 0.0, 0.0)), 0.0);
  float gRefract = max(dot(surfNorm, lightDir), 0.0);
  float bRefract = max(dot(surfNorm, lightDir - vec3(split, 0.0, 0.0)), 0.0);

  vec3 prismCol = vec3(pow(rRefract, 6.0), pow(gRefract, 6.0), pow(bRefract, 6.0));
  
  // Sharp diamond glint specular
  vec3 halfVec = normalize(lightDir + vec3(0.0, 0.0, 1.0));
  float glint = pow(max(dot(surfNorm, halfVec), 0.0), 48.0) * specularGlint;

  // Gemstone rich color base
  vec3 gemTone = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + gemstoneHue * 6.283);
  vec3 col = gemTone * prismCol * 2.2 + vec3(glint * 1.5);
  col += gemTone * (1.0 - edge) * 1.2; // Glowing facet boundary seams

  // Mask out outer boundary to keep overlay negative space
  col *= smoothstep(1.3, 0.25, length(uv));

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
