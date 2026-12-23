/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Luminous Voronoi stained-glass cells and faceted shading with neon borders for Layer 4.",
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
float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  vec2 p = uv * uScale;
  float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
  float audioBoost = shapeAudio(uAudioMid);

  vec2 n = floor(p);
  vec2 f = fract(p);

  float m_dist1 = 8.0;
  float m_dist2 = 8.0;
  vec2 m_point = vec2(0.0);

  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.5 * sin(t + 6.2831 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < m_dist1) {
        m_dist2 = m_dist1;
        m_dist1 = d;
        m_point = r;
      } else if (d < m_dist2) {
        m_dist2 = d;
      }
    }
  }

  float f1 = sqrt(m_dist1);
  float f2 = sqrt(m_dist2);
  float edge = f2 - f1;

  vec3 cellColor = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + n.x * 0.1 + n.y * 0.15));
  float facet = dot(m_point, vec2(0.707)) * uFacetDepth;
  
  vec3 col = cellColor * (0.5 + facet + audioBoost * 0.5);
  float border = smoothstep(0.0, 0.08 * uEdgeGlow, edge);
  col = mix(vec3(0.0, 0.8, 1.0) * uEdgeGlow, col, border);

  gl_FragColor = vec4(col, 1.0);
}
