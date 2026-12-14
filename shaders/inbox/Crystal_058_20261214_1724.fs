/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prismatic Crystal Facet Caustics",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "chromaticDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.1 },
    { "NAME": "causticIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemTone", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

float voronoiDist(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float m_dist = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      m_dist = min(m_dist, d);
    }
  }
  return sqrt(m_dist);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  vec2 p = uv * facetScale;
  float eps = 0.008;
  float dR = voronoiDist(p + vec2(chromaticDispersion, 0.0), t);
  float dG = voronoiDist(p, t);
  float dB = voronoiDist(p - vec2(chromaticDispersion, 0.0), t);

  vec2 grad = vec2(
    voronoiDist(p + vec2(eps, 0.0), t) - voronoiDist(p - vec2(eps, 0.0), t),
    voronoiDist(p + vec2(0.0, eps), t) - voronoiDist(p - vec2(0.0, eps), t)
  );
  vec3 n = normalize(vec3(-grad, 0.15));
  vec3 lDir = normalize(vec3(cos(t), sin(t), 0.7));
  float spec = pow(max(dot(reflect(-vec3(0.0, 0.0, 1.0), n), lDir), 0.0), 45.0);

  float caustR = pow(1.0 - dR, 4.0);
  float caustG = pow(1.0 - dG, 4.0);
  float caustB = pow(1.0 - dB, 4.0);
  vec3 caustic = vec3(caustR, caustG, caustB) * causticIntensity * (0.8 + 0.4 * audioBass + 0.3 * beat);

  vec3 tint = hsv2rgb(vec3(fract(0.65 + hueShift + (dR - dB) * 0.5), 0.8, 1.0)) * gemTone.rgb;
  vec3 col = caustic * tint + vec3(1.0) * spec * 1.5;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
