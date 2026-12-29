/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Analytical Voronoi polygonal cell gradients compute RGB chromatic dispersion, sharp caustic rays, and glittering sparkles.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.5,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float voronoiEdgeFast(vec2 p, float t) {
  vec2 n = floor(p), f = fract(p);
  float d1 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      float d = length(g + o - f);
      d1 = min(d1, d);
    }
  }
  return d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * uSpeed;
  float sparkle = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  float vR = voronoiEdgeFast(p + vec2(uDispersion, 0.0), t);
  float vG = voronoiEdgeFast(p, t);
  float vB = voronoiEdgeFast(p - vec2(uDispersion, 0.0), t);

  vec3 col = vec3(0.0);
  col.r = pow(1.0 - clamp(vR, 0.0, 1.0), 3.0);
  col.g = pow(1.0 - clamp(vG, 0.0, 1.0), 3.0);
  col.b = pow(1.0 - clamp(vB, 0.0, 1.0), 3.0);

  float glint = pow(clamp(1.0 - vG, 0.0, 1.0), 6.0) * (uSparkle + 3.0 * sparkle);
  col += vec3(0.9, 0.95, 1.0) * glint;

  vec3 gemTone = vec3(0.1, 0.4, 0.8) * col.r + vec3(0.1, 0.8, 0.5) * col.g + vec3(0.6, 0.1, 0.8) * col.b;
  col = gemTone + col * 0.8;

  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
