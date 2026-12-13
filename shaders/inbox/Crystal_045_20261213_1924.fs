/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "specularGlint", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "crystalTint", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Voronoi cell facet computation
vec3 voronoiFacet(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(mr, sqrt(md));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = fract(TIME * speed / 8.0) * 6.2831853;
  float beatGlint = (pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioHigh) * 0.3;

  vec2 p = uv * facetDensity;
  vec3 vData = voronoiFacet(p, tLoop);
  vec2 facetGrad = normalize(vData.xy + 0.001);
  vec3 normal = normalize(vec3(facetGrad * 0.45, 0.85));

  // Light reflection & Chromatic dispersion rays
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.5));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(dot(normal, halfVec), 0.0), 36.0) * (specularGlint + beatGlint);

  // Prism chromatic split across facets
  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float shift = float(i - 1) * dispersion;
    vec3 vDisp = voronoiFacet(p + facetGrad * shift, tLoop);
    float edge = smoothstep(0.02, 0.09, vDisp.z);
    col[i] = edge * (0.2 + 0.8 * abs(dot(normal, vec3(float(i) * 0.3, 0.2, 0.9))));
  }

  // Caustic rays and glittering highlights
  float caustics = pow(max(0.0, sin(vData.z * 18.0 + tLoop * 2.0)), 6.0) * 0.7;
  col = col * crystalTint.rgb * 1.5 + vec3(spec) + vec3(caustics * 0.6);

  // Obsidian negative space falloff
  float vignette = smoothstep(0.85, 0.2, length(uv));
  col *= vignette;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
