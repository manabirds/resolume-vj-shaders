/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "facetSharpness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  vec2 mg, mr;
  float md = 8.0;

  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 offset = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + offset - f;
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
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);

  vec3 v = voronoiFacets(uv * cellDensity, t);
  vec3 normal = normalize(vec3(-v.xy * facetSharpness, 0.8));

  // Orbiting light source
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  // Prismatic dispersion calculation
  float diffR = max(0.0, dot(normal, refract(lightDir, normal, 1.0 - dispersion)));
  float diffG = max(0.0, dot(normal, lightDir));
  float diffB = max(0.0, dot(normal, refract(lightDir, normal, 1.0 + dispersion)));

  // Caustic rays and glittering specular facets
  vec3 halfVec = normalize(lightDir + viewDir);
  float spec = pow(max(0.0, dot(normal, halfVec)), 32.0) * specularGlow * (1.0 + beat * 1.2);
  float caustics = pow(1.0 - v.z, 3.5) * 1.5;

  vec3 col = gemColor.rgb * vec3(diffR, diffG, diffB) * 1.3;
  col += vec3(diffR, diffG, diffB) * caustics * 0.8;
  col += vec3(1.0, 0.95, 0.9) * spec * 2.0;
  col *= smoothstep(1.3, 0.3, length(uv));

  gl_FragColor = vec4(col, 1.0);
}
