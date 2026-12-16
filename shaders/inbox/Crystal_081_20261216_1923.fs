/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal Facet & Caustic Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "crystalScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

// 2D Voronoi facet cells
vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * vec2(sin(t + 6.2831853 * o.x), cos(t + 6.2831853 * o.y));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.35;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  
  vec2 p = uv * crystalScale;
  vec3 vData = voronoi(p, t);
  
  // Facet normal vector
  vec3 facetNorm = normalize(vec3(vData.yz, 0.35));
  vec3 lDir = normalize(vec3(cos(t), sin(t), 0.7));
  vec3 vDir = vec3(0.0, 0.0, 1.0);
  
  // Chromatic dispersion
  vec3 refrR = refract(-vDir, facetNorm, 1.0 / (1.50 - dispersion));
  vec3 refrG = refract(-vDir, facetNorm, 1.0 / 1.50);
  vec3 refrB = refract(-vDir, facetNorm, 1.0 / (1.50 + dispersion));
  
  float specR = pow(max(dot(reflect(-lDir, facetNorm), refrR), 0.0), 16.0);
  float specG = pow(max(dot(reflect(-lDir, facetNorm), refrG), 0.0), 16.0);
  float specB = pow(max(dot(reflect(-lDir, facetNorm), refrB), 0.0), 16.0);
  
  vec3 prismCol = vec3(specR, specG, specB) * 1.5;
  float facetBorder = 0.02 / (vData.x + 0.02);
  
  vec3 gCol = gemColor.rgb;
  if (hueShift > 0.01) {
    gCol = mix(gCol, gCol.gbr, hueShift);
  }
  
  float rad = length(uv);
  float centerMask = smoothstep(0.9, 0.15, rad);
  
  vec3 finalCol = (prismCol + gCol * facetBorder * (0.8 + beat * 0.6)) * centerMask * glowIntensity;
  finalCol = finalCol / (finalCol + vec3(1.0)) * 1.4;
  
  float alpha = clamp(max(finalCol.r, max(finalCol.g, finalCol.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), alpha);
}
