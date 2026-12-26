/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Isolated polygonal Voronoi crystal shards float against black space, throwing split RGB refraction rainbows and razor specular flashes as an unseen light sweeps around their facets.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.1,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.01,
      "MAX": 0.15
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float voronoiEdge(vec2 p, float t) {
  vec2 n = floor(p), f = fract(p);
  float d1 = 8.0, d2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.42 * sin(t + 6.2831853 * o);
      float d = length(g + o - f);
      if (d < d1) { d2 = d1; d1 = d; } else if (d < d2) { d2 = d; }
    }
  }
  return d2 - d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  vec2 p = uv * uScale;
  float edgeR = voronoiEdge(p - vec2(uDispersion, 0.0), t);
  float edgeG = voronoiEdge(p, t);
  float edgeB = voronoiEdge(p + vec2(uDispersion, 0.0), t);
  
  float shR = pow(clamp(1.0 - edgeR, 0.0, 1.0), 8.0);
  float shG = pow(clamp(1.0 - edgeG, 0.0, 1.0), 8.0);
  float shB = pow(clamp(1.0 - edgeB, 0.0, 1.0), 8.0);
  
  vec3 col = vec3(shR, shG, shB) * uGlow;
  col += vec3(0.1, 0.7, 1.0) * pow(1.0 - abs(edgeG), 4.0) * 0.5;
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
