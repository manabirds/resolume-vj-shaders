/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Dazzling multi-faceted crystal cells refract light into sharp RGB chromatic dispersion bands and glittering specular caustic networks.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 12.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCaustic",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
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
  uv *= uScale;
  float t = mod(TIME * speed, 8.0);

  float edgeR = voronoiEdge(uv - vec2(0.01 * uDispersion, 0.0), t);
  float edgeG = voronoiEdge(uv, t);
  float edgeB = voronoiEdge(uv + vec2(0.01 * uDispersion, 0.0), t);

  vec3 col = vec3(
    smoothstep(0.05, 0.0, edgeR),
    smoothstep(0.05, 0.0, edgeG),
    smoothstep(0.05, 0.0, edgeB)
  ) * uCaustic;

  col += vec3(0.1, 0.4, 0.8) * (1.0 - length(uv) * 0.1);
  col /= (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
