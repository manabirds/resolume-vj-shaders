/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "specularGlint", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
// Fast analytical Voronoi-like cell normal
vec3 voronoiNormal(vec2 p, vec2 tCirc) {
  vec2 g = floor(p);
  vec2 f = fract(p);
  float minDist = 8.0;
  vec2 minPoint = vec2(0.0);
  
  for(int y = -1; y <= 1; y++) {
    for(int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 randP = sin(vec2(dot(g + neighbor, vec2(127.1, 311.7)), dot(g + neighbor, vec2(269.5, 183.3)))) * 43758.5453;
      vec2 pt = 0.5 + 0.4 * sin(randP + tCirc.x * 2.0 + tCirc.y * 1.5);
      vec2 diff = neighbor + pt - f;
      float dist = dot(diff, diff);
      if(dist < minDist) {
        minDist = dist;
        minPoint = diff;
      }
    }
  }
  return normalize(vec3(-minPoint, 0.45));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.785398, 6.2831853);
  vec2 tCirc = vec2(cos(t), sin(t));
  
  float distCenter = length(uv);
  float centerMask = smoothstep(0.85, 0.15, distCenter); // Centered gem vignette
  
  // Prismatic chromatic dispersion sampling
  vec3 col = vec3(0.0);
  vec2 rP = uv * facetDensity;
  vec2 gP = uv * (facetDensity + dispersion * 3.0);
  vec2 bP = uv * (facetDensity + dispersion * 6.0);
  
  vec3 nR = voronoiNormal(rP, tCirc);
  vec3 nG = voronoiNormal(gP, tCirc);
  vec3 nB = voronoiNormal(bP, tCirc);
  
  vec3 lightDir = normalize(vec3(tCirc.x * 0.8, tCirc.y * 0.8, 0.9));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  
  // Specular facet glints
  float specR = pow(max(dot(nR, normalize(lightDir + viewDir)), 0.0), 28.0);
  float specG = pow(max(dot(nG, normalize(lightDir + viewDir)), 0.0), 28.0);
  float specB = pow(max(dot(nB, normalize(lightDir + viewDir)), 0.0), 28.0);
  
  col.r = specR * 1.4 + pow(max(dot(nR, lightDir), 0.0), 2.0) * 0.6;
  col.g = specG * 1.4 + pow(max(dot(nG, lightDir), 0.0), 2.0) * 0.6;
  col.b = specB * 1.4 + pow(max(dot(nB, lightDir), 0.0), 2.0) * 0.6;
  
  // Caustic rays radiating outward
  float rays = sin(atan(uv.y, uv.x) * 12.0 + tCirc.x * 3.0) * 0.5 + 0.5;
  col += vec3(0.2, 0.7, 1.0) * rays * causticPower * exp(-distCenter * 3.0) * (1.0 + audioHigh * 0.8);
  col *= centerMask * specularGlint;
  
  // Gem tint
  vec3 gemTone = 0.5 + 0.5 * cos(t + uv.xyx * 2.0 + vec3(0.0, 2.1, 4.2) + hueShift * 6.28);
  col = mix(col, col * gemTone * 1.6, 0.45);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
