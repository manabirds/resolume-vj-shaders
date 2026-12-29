/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Luminous Voronoi stained-glass cells glow with shifting neon hues, separated by razor-sharp dark lead lines and bright bevel highlights.",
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  vec2 p = uv * uScale;
  vec2 n = floor(p), f = fract(p);
  float d1 = 8.0, d2 = 8.0;
  vec2 cellId = vec2(0.0);
  
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.42 * sin(t + 6.2831853 * fract(sin(dot(n + g, vec2(127.1, 311.7))) * 43758.5453));
      float d = length(g + o - f);
      if (d < d1) {
        d2 = d1;
        d1 = d;
        cellId = n + g;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  
  float edge = d2 - d1;
  float glow = pow(clamp(1.0 - edge * uEdgeGlow, 0.0, 1.0), 2.0);
  
  float h = fract(sin(dot(cellId, vec2(12.9898, 78.233))) * 43758.5453);
  vec3 cellCol = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  
  vec3 col = cellCol * glow * (1.0 + uAudioMid);
  col += vec3(0.2, 0.9, 1.0) * smoothstep(0.05, 0.0, edge);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}
