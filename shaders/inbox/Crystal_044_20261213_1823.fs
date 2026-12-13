/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "dispersionGain", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "causticPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Fast analytical Voronoi Facet Normals
vec3 voronoiNormal(vec2 x, vec2 tC) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 r = g + 0.5 + 0.35 * sin(o * 6.2831853 + tC.yx * 2.0) - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return normalize(vec3(-mr, 0.45));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + audioBass * 0.25;

  vec2 p = uv * facetDensity;
  vec3 N = voronoiNormal(p, tCircle);
  vec3 L = normalize(vec3(tCircle.x * 0.8, tCircle.y * 0.8, 0.7));

  // RGB Chromatic Dispersion (Refraction split)
  float disp = 0.06 * dispersionGain;
  float rDiff = max(dot(refract(vec3(0, 0, -1), N, 0.7), L), 0.0);
  float gDiff = max(dot(refract(vec3(0, 0, -1), N, 0.7 + disp), L), 0.0);
  float bDiff = max(dot(refract(vec3(0, 0, -1), N, 0.7 + disp * 2.0), L), 0.0);

  vec3 facetColor = vec3(pow(rDiff, 4.0), pow(gDiff, 4.0), pow(bDiff, 4.0));
  
  // Caustic Sparkle Rays
  float caustic = pow(max(dot(N, L), 0.0), 32.0) * causticPower * (1.2 + beat);
  
  vec3 baseGem = hsv2rgb(vec3(fract(gemColor.r + hueShift), 0.8, 0.95));
  vec3 col = facetColor * baseGem * 2.2 + vec3(caustic * 1.5);

  // Facet edge highlights
  vec2 grad = vec2(dFdx(N.x), dFdy(N.y));
  col += vec3(length(grad) * 1.5) * baseGem;

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(col, 1.0);
}
