/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "refractSplit", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash22(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, vec2 tCirc) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      vec2 delta = sin(tCirc + o * 6.2831853) * 0.35;
      vec2 r = g + o + delta - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.6 * audioBass);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCirc = vec2(cos(t), sin(t));

  vec2 p = uv * facetDensity;
  vec3 vData = voronoi(p, tCirc);
  float d = vData.x;
  vec2 dir = vData.yz;

  vec3 facetNormal = normalize(vec3(dir * 1.8, 1.0 - d));
  vec3 lightDir = normalize(vec3(cos(t * 0.6), sin(t * 0.6), 1.2));
  float spec = pow(max(dot(facetNormal, lightDir), 0.0), 36.0);

  float caust = pow(1.0 - d, 4.0) * (1.2 + beat * 0.5);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (d * 1.5 + vec3(0.0, 0.33, 0.67) + hueShift + t * 0.1));

  vec3 col = gemColor.rgb * caust * 0.7;
  col += rainbow * refractSplit * 10.0 * caust;
  col += vec3(1.0) * spec * sparkleGlow * (0.8 + 0.4 * audioHigh);
  col += vec3(0.015, 0.02, 0.035);

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
