/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Diamond Facets Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "specularBoost", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Fast Voronoi returning cell distances & facet normals
vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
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
        mg = g;
      }
    }
  }
  return vec3(mr, sqrt(md));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Crystal mask to keep deep obsidian background
  float mask = smoothstep(0.85, 0.15, length(uv));
  vec2 cuv = uv * gridDensity;

  vec3 v = voronoi(cuv, t);
  vec3 norm = normalize(vec3(v.xy, 0.45));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.8));

  // RGB Chromatic Dispersion calculation
  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float shift = (float(c) - 1.0) * dispersion;
    vec3 refRay = refract(vec3(0.0, 0.0, -1.0), norm, 0.65 + shift);
    float caustic = pow(max(0.0, dot(refRay, lightDir)), 16.0);
    col[c] = caustic * 1.5;
  }

  // Specular facet glints
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * specularBoost;
  col += gemColor.rgb * (col * 1.2 + spec * 2.0);
  col += vec3(1.0) * spec * (1.0 + beat * 1.5);

  // Facet crisp edges
  float edge = smoothstep(0.02, 0.08, v.z) * (1.0 - smoothstep(0.4, 0.45, v.z));
  col += gemColor.rgb * edge * 0.7;
  col *= mask;

  col = clamp(col / (1.0 + col * 0.15), 0.0, 1.0);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
