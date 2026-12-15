/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Facet and Gemstone Caustics",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "causticSpread", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// Fast Voronoi cell facet computation
vec3 voronoiFacets(vec2 p, vec2 tCircle) {
  vec2 g = floor(p);
  vec2 f = fract(p);
  vec2 mg = vec2(0.0);
  float md = 8.0;
  
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 b = vec2(float(i), float(j));
      vec2 r = b - f + sin(dot(g + b, vec2(12.7, 31.4)) + tCircle.x * 2.0 + tCircle.y) * 0.45;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mg = b;
      }
    }
  }
  return vec3(sqrt(md), mg);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProgress * 6.2831853;
  vec2 tCircle = vec2(cos(loopAngle), sin(loopAngle));
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.7 + 0.5 * audioBass);

  // Bounded crystal medallion shape
  float r = length(uv);
  float gemShape = smoothstep(0.55, 0.48, r);
  if (gemShape <= 0.001) {
    gl_FragColor = vec4(0.0);
    return;
  }

  // Facet normals and chromatic dispersion
  vec3 col = vec3(0.0);
  vec2 p = uv * facetScale;

  for (int i = 0; i < 3; i++) {
    float shift = (float(i) - 1.0) * dispersion;
    vec2 sampleUV = p + vec2(shift * tCircle.x, shift * tCircle.y);
    vec3 v = voronoiFacets(sampleUV, tCircle);
    
    // Sharp crystal facet edge
    float facetEdge = smoothstep(0.03, 0.12, v.x) * (1.0 - smoothstep(0.35, 0.42, v.x));
    
    // Caustic refraction sparkle
    float caustic = pow(sin(v.x * causticSpread + loopAngle * 2.0), 12.0) * 1.5;
    
    // Directional specular hit
    vec2 lightDir = normalize(tCircle);
    float spec = pow(max(dot(normalize(sampleUV), lightDir), 0.0), 32.0) * 2.5;

    float channelVal = (facetEdge * 0.7 + caustic * 0.8 + spec * 0.5) * gemShape;
    if (i == 0) col.r += channelVal;
    if (i == 1) col.g += channelVal;
    if (i == 2) col.b += channelVal;
  }

  // Gemstone tone mapping (Sapphire, Amethyst, Opal)
  vec3 gemTint = hsv2rgb(vec3(fract(0.68 + hueShift + r * 0.3), 0.75, 1.0));
  col *= gemTint * glowIntensity * (1.0 + beatPulse * 0.4);
  col = col / (1.0 + col * 0.35);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
