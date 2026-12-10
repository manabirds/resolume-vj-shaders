/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cellScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "rotation", "TYPE": "float", "DEFAULT": 0.3, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 0.95, 1.0] },
    { "NAME": "specularColor", "TYPE": "color", "DEFAULT": [0.95, 0.8, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 uv, float loopT) {
  vec2 g = floor(uv);
  vec2 f = fract(uv);
  vec2 res = vec2(8.0);
  vec2 id = vec2(0.0);
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 lattice = vec2(float(x), float(y));
      vec2 h = hash2(g + lattice);
      vec2 offset = 0.5 + 0.4 * vec2(cos(h.x * 6.2831853 + loopT), sin(h.y * 6.2831853 + loopT));
      vec2 diff = lattice + offset - f;
      float d = dot(diff, diff);
      if (d < res.x) {
        res.y = res.x;
        res.x = d;
        id = h;
      } else if (d < res.y) {
        res.y = d;
      }
    }
  }
  return vec3(sqrt(res.x), sqrt(res.y), id.x + id.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopT = loopProgress * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.3;

  float rotAngle = loopT * rotation * 0.5;
  mat2 rot = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
  vec2 p = rot * uv * cellScale;

  vec3 col = vec3(0.005, 0.008, 0.015);

  // Spectral RGB Caustic Samples
  for (int i = 0; i < 3; i++) {
    float shift = (float(i) - 1.0) * dispersion * (1.0 + beat);
    vec3 v = voronoiFacets(p + vec2(shift, -shift), loopT);
    float border = v.y - v.x;
    float facetLight = clamp(0.015 / (border + 0.006), 0.0, 3.0);
    float normalZ = sqrt(max(0.0, 1.0 - v.x * 1.5));
    vec3 norm = normalize(vec3(cos(v.z * 12.0), sin(v.z * 12.0), normalZ + 0.5));
    vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 1.2));
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 24.0);
    
    float channelVal = facetLight * causticGlow * 0.35 + spec * 0.6;
    if (i == 0) col.r += channelVal * gemColor.r;
    if (i == 1) col.g += channelVal * gemColor.g;
    if (i == 2) col.b += channelVal * gemColor.b;
  }

  // Glittering High-Gloss Highlights
  float sparkle = pow(fract(sin(dot(floor(p), vec2(41.1, 73.9)) + loopProgress * 32.0) * 43758.5453), 20.0);
  col += specularColor.rgb * sparkle * 1.8 * (0.8 + beat);

  // Obsidian vignette
  col *= smoothstep(1.3, 0.2, length(uv));
  col = col / (1.0 + col * 0.5);
  gl_FragColor = vec4(col, 1.0);
}
