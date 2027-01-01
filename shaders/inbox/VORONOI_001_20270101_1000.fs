/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Luminous faceted Voronoi glass panes fill the canvas behind sharp glowing seam lines, tilting each cell toward drifting point lights while slow buoyant seed migration reshapes translucent chromatic prisms.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 14.0
    },
    {
      "NAME": "uEdgeGlow",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.3,
      "MAX": 3.5
    },
    {
      "NAME": "uFacetDepth",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uAudioMid",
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
      if (d < d1) {
        d2 = d1;
        d1 = d;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  return d2 - d1;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;

  vec2 p = uv * uScale;
  float edge = voronoiEdge(p, t);
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  vec3 col = vec3(0.1, 0.2, 0.4) * (1.0 - edge * uFacetDepth);
  float line = smoothstep(0.05, 0.0, edge);
  col += vec3(0.0, 0.9, 0.8) * line * uEdgeGlow * (1.0 + audioBoost);

  gl_FragColor = vec4(col, 1.0);
}
