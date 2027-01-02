/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Beveled stained-glass Voronoi cells drift in slow tectonic motion, casting directional specular sheen across tinted facets bordered by molten neon mortar seams.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.283185 * (vec3(1.0, 1.0, 1.0) * t + vec3(0.1, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv * uScale;
  float t = mod(TIME * uSpeed, 8.0) * (PI * 0.25);
  float audioKick = shapeAudio(uAudioMid);

  vec2 ip = floor(p);
  vec2 fp = fract(p);
  float f1 = 8.0, f2 = 8.0;
  vec2 nearestCell = vec2(0.0);
  vec2 nearestOffset = vec2(0.0);

  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(ip + g);
      vec2 jitter = 0.5 + 0.4 * vec2(cos(t + o.x * 6.28318), sin(t + o.y * 6.28318));
      vec2 r = g + jitter - fp;
      float d = length(r);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        nearestCell = ip + g;
        nearestOffset = r;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }

  float edgeDist = f2 - f1;
  float edge = 0.035 / max(edgeDist, 0.005) * uEdgeGlow;
  vec2 cellHash = hash2(nearestCell);
  vec3 cellColor = palette(cellHash.x + hueShift);

  vec2 normalXY = normalize(nearestOffset + 0.0001);
  vec3 lightDir = normalize(vec3(0.5, 0.7, 1.0));
  float diffuse = clamp(dot(vec3(normalXY * uFacetDepth, 1.0), lightDir), 0.1, 1.0);
  float specular = pow(max(0.0, dot(reflect(-lightDir, vec3(normalXY, 1.0)), vec3(0.0, 0.0, 1.0))), 8.0);

  vec3 col = cellColor * (diffuse * 0.7 + 0.2) + specular * 0.4;
  col += vec3(0.2, 0.9, 1.0) * edge * (1.0 + 1.5 * audioKick);
  col = col / (1.0 + col);

  gl_FragColor = vec4(col, 1.0);
}
