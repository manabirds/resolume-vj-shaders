/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sparkle", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

vec3 voronoiNorm(vec2 uv, float t) {
  vec2 g = floor(uv);
  vec2 f = fract(uv);
  vec2 res = vec2(8.0);
  vec2 selectedId = vec2(0.0);
  
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 lattice = vec2(float(x), float(y));
      vec2 offset = hash2(g + lattice);
      offset = 0.5 + 0.5 * sin(t + 6.283185 * offset);
      vec2 r = lattice + offset - f;
      float d = dot(r, r);
      if (d < res.x) {
        res.y = res.x;
        res.x = d;
        selectedId = offset;
      }
    }
  }
  return normalize(vec3(f - selectedId, 0.5));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398 + phase * 6.283185;
  
  vec2 st = uv * cellDensity;
  vec3 norm = voronoiNorm(st, t);
  
  // Dispersion chromatic aberration
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  float rDiff = max(0.0, dot(norm, normalize(lightDir + vec3(dispersion, 0, 0))));
  float gDiff = max(0.0, dot(norm, lightDir));
  float bDiff = max(0.0, dot(norm, normalize(lightDir - vec3(dispersion, 0, 0))));
  
  // Facet Specular Highlights
  vec3 specRef = reflect(-lightDir, norm);
  float spec = pow(max(0.0, specRef.z), 32.0) * sparkle;
  
  vec3 col = vec3(rDiff, gDiff, bDiff) * 0.8 + vec3(spec);
  
  // Gem Tones tint
  vec3 gemTint = 0.5 + 0.5 * cos(hueShift * 6.283 + vec3(0, 2, 4) + length(uv)*3.0);
  col *= gemTint;
  
  // Sharp Caustics lines
  float caustic = pow(sin(norm.x * 10.0 + norm.y * 10.0), 8.0);
  col += vec3(caustic * 0.6) * (1.0 + audioHigh);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.5, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
