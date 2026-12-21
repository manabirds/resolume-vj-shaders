/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Prismatic Crystal Facets",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "specularGloss", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float audioKick = pow(clamp(audioBass, 0.0, 1.0), 2.5);

  // Faceted crystal voronoi
  vec2 gv = uv * cellDensity;
  vec2 id = floor(gv);
  vec2 f = fract(gv);

  vec2 minP = vec2(0.0);
  float minDist = 10.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 p = hash2(id + neighbor);
      p = 0.5 + 0.4 * sin(t + 6.2831853 * p);
      vec2 diff = neighbor + p - f;
      float dist = length(diff);
      if (dist < minDist) {
        minDist = dist;
        minP = diff;
      }
    }
  }

  // 2.5D Facet Normal & Light Source
  vec3 n = normalize(vec3(minP, 0.4));
  vec3 l = normalize(vec3(cos(t), sin(t), 0.8));
  float diff = max(dot(n, l), 0.0);
  float spec = pow(max(dot(reflect(-l, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);

  // Prismatic Chromatic Dispersion
  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float dispOffset = (float(c) - 1.0) * dispersion;
    float caustic = sin(dot(minP, vec2(15.0, 12.0)) + dispOffset * 5.0 + t);
    col[c] = (diff * 0.4 + spec * specularGloss + pow(max(caustic, 0.0), 6.0) * 1.5) * (1.0 + audioKick * 0.8);
  }

  // Gem tone tints (Sapphire / Amethyst)
  vec3 gemTint = 0.5 + 0.5 * cos(hueShift * 6.28 + vec3(0.2, 1.5, 3.2));
  col *= gemTint * smoothstep(0.7, 0.2, length(uv));

  // Tone-mapping and black floor
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
