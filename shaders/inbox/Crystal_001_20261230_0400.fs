/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Polygonal gem facets split white light into sharp chromatic dispersion spectra, casting dancing caustic light webs across the surface.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 8.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.0,
      "MAX": 0.15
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
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float voronoi(vec2 p, float t) {
  vec2 n = floor(p), f = fract(p);
  float m = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.5 * sin(t + 6.283 * fract(sin(dot(n + g, vec2(127.1, 311.7))) * 43758.5453));
      float d = length(g + o - f);
      m = min(m, d);
    }
  }
  return m;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  vec2 p = uv * uScale;
  float v1 = voronoi(p - vec2(uDispersion, 0.0), t);
  float v2 = voronoi(p, t);
  float v3 = voronoi(p + vec2(uDispersion, 0.0), t);
  
  vec3 col = vec3(v1, v2, v3);
  col = 1.0 - col;
  col = pow(col, vec3(3.0));
  
  col *= vec3(0.2, 0.8, 1.0) * 2.0;
  col = acesApprox(col);
  
  gl_FragColor = vec4(col, 1.0);
}
