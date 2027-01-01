/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer4 / Main Visual] Full-frame stained-glass Voronoi panes separated by luminous fractured seams angle subtly through 3D light, casting sharp directional specular shading across drifting crystalline facets.",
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0);
  float audioPulse = shapeAudio(uAudioMid) * 0.3;
  
  vec2 p = uv * uScale;
  vec2 n = floor(p), f = fract(p);
  
  float d1 = 8.0, d2 = 8.0;
  vec2 nearestCell = vec2(0.0);
  
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.45 * sin(t + 6.2831853 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
      float d = length(g + o - f);
      if (d < d1) {
        d2 = d1;
        d1 = d;
        nearestCell = n + g;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  
  float edge = d2 - d1;
  float facet = (d1 * uFacetDepth + audioPulse);
  
  vec3 cellColor = 0.5 + 0.5 * cos(6.2831853 * (nearestCell.x * 0.1 + vec3(0.0, 0.33, 0.67)));
  vec3 col = cellColor * (1.5 - facet);
  
  float seam = smoothstep(0.0, 0.08, edge);
  vec3 edgeCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.8), fract(nearestCell.y * 0.2));
  col = mix(edgeCol * uEdgeGlow, col, seam);
  
  col = col / (1.0 + col);
  gl_FragColor = vec4(col, 1.0);
}
