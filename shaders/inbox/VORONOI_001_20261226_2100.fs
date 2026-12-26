/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Luminous stained-glass Voronoi cells feature faceted bevel shading and glowing neon borders that shift subtly in hue across the entire canvas.",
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  vec2 n = floor(p);
  vec2 f = fract(p);
  
  float d1 = 8.0, d2 = 8.0;
  vec2 nearCell = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.42 * sin(t + 6.2831853 * fract(sin(vec2(dot(n + g, vec2(127.1, 311.7)), dot(n + g, vec2(269.5, 183.3)))) * 43758.5453));
      vec2 r = g + o - f;
      float d = length(r);
      if (d < d1) {
        d2 = d1;
        d1 = d;
        nearCell = n + g;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  
  float edge = d2 - d1;
  float border = smoothstep(0.0, 0.08, edge);
  float facetShade = (1.0 - d1 * uFacetDepth) * (1.0 + audio * 1.5);
  
  float hash = fract(sin(dot(nearCell, vec2(12.9898, 78.233))) * 43758.5453);
  vec3 cBase = mix(vec3(0.05, 0.1, 0.4), vec3(0.4, 0.05, 0.3), hash);
  vec3 cNeon = vec3(0.0, 0.9, 1.0);
  
  vec3 col = cBase * facetShade;
  col += cNeon * (1.0 - border) * uEdgeGlow;
  
  col *= smoothstep(0.8, 0.2, length(uv));
  gl_FragColor = vec4(col, 1.0);
}
