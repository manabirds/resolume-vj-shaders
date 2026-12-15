/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "prismDispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "gemHue", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulseGlow", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

vec3 voronoiCrystal(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float md = 8.0;
  vec2 mr;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed * 0.125, 1.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * pulseGlow + audioHigh * 0.3;

  // Prismatic chromatic dispersion by sampling shifted Voronoi
  vec3 vR = voronoiCrystal(uv * facetDensity + vec2(prismDispersion, 0.0), t);
  vec3 vG = voronoiCrystal(uv * facetDensity, t);
  vec3 vB = voronoiCrystal(uv * facetDensity - vec2(prismDispersion, 0.0), t);

  // Sharp facet edge SDF
  float edge = 0.004 / (abs(vG.x - 0.5) + 0.005);
  vec3 norm = normalize(vec3(vG.yz, 0.35));
  vec3 lDir = normalize(vec3(cos(t) * 0.7, sin(t) * 0.7, 0.6));
  float spec = pow(max(dot(norm, lDir), 0.0), 40.0) * 1.5;

  vec3 col = vec3(0.0);
  col.r = (0.005 / (abs(vR.x - 0.5) + 0.008)) * 0.9;
  col.g = (0.005 / (abs(vG.x - 0.5) + 0.008)) * 1.1;
  col.b = (0.005 / (abs(vB.x - 0.5) + 0.008)) * 1.3;

  // Gem tint
  vec3 gemColor = 0.5 + 0.5 * cos(6.2831853 * (gemHue + vec3(0.0, 0.33, 0.67)));
  col = mix(col, col * gemColor * 1.8, 0.75);
  col += vec3(0.95, 0.98, 1.0) * spec * causticGlow * (1.0 + beat * 2.0);

  // Center obsidian mask
  float mask = smoothstep(0.8, 0.2, length(uv));
  col *= mask;
  col = col / (1.0 + col * 0.6);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
