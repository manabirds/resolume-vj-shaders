/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.0, "MAX": 0.35 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioReact", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 r = g + 0.5 * sin(t + 6.2831853 * o) - f;
      float d = dot(r, r);
      if(d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  md = 8.0;
  for(int j = -2; j <= 2; j++) {
    for(int i = -2; i <= 2; i++) {
      vec2 g = mg + vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 r = g + 0.5 * sin(t + 6.2831853 * o) - f;
      if(dot(mr - r, mr - r) > 0.00001)
        md = min(md, dot(0.5 * (mr + r), normalize(r - mr)));
    }
  }
  return vec3(md, mr);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioReact * (0.3 + 0.7 * audioBass);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;

  // Facet rotation and zoom
  float a = tLoop * 0.25;
  mat2 rot = mat2(cos(a), -sin(a), sin(a), cos(a));
  vec2 p = rot * uv * (facetDensity + beatPulse * 0.5);

  // Chromatic refraction facets
  vec3 vR = voronoi(p + vec2(dispersion, -dispersion), tLoop);
  vec3 vG = voronoi(p, tLoop);
  vec3 vB = voronoi(p - vec2(dispersion, -dispersion), tLoop);

  // Facet boundary caustic beams
  float edgeR = 1.0 - smoothstep(0.01, 0.12, vR.x);
  float edgeG = 1.0 - smoothstep(0.01, 0.12, vG.x);
  float edgeB = 1.0 - smoothstep(0.01, 0.12, vB.x);

  // Specular normal calculation
  vec3 nml = normalize(vec3(vG.y, vG.z, 0.35));
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));
  float diff = max(dot(nml, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, nml), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);

  // Radial center vignette to keep background pure black at boundaries
  float mask = smoothstep(0.9, 0.2, length(uv));

  // Gem chromatic color synthesis
  vec3 baseGem = hsv2rgb(vec3(fract(hueShift + 0.6 + 0.15 * sin(tLoop + vG.x * 3.0)), 0.85, 0.95));
  vec3 col = vec3(edgeR, edgeG, edgeB) * causticPower * baseGem;
  col += spec * specularGlow * vec3(1.0, 0.95, 0.9);
  col += diff * 0.25 * baseGem * (1.0 - vG.x);
  col *= mask;

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
