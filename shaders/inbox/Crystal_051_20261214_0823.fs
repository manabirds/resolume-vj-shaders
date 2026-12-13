/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "sparkleGain", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightOrbit", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), mr);
}

vec3 hsv(float h, float s, float v) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(vec3(h) + K.xyz) * 6.0 - K.www);
  return v * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), s);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float t = tLoop * 6.2831853;

  vec2 p = uv * facetScale;
  vec3 v = voronoi(p, t);
  vec2 cellOffset = v.yz;
  vec3 norm = normalize(vec3(cellOffset, 0.35));

  vec3 lightPos = vec3(cos(t * lightOrbit) * 1.5, sin(t * lightOrbit) * 1.5, 1.0);
  vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  // Chromatic dispersion (refract split for R, G, B channels)
  vec3 col = vec3(0.0);
  float diff = max(dot(norm, lightDir), 0.0);
  vec3 halfV = normalize(lightDir + viewDir);
  float spec = pow(max(dot(norm, halfV), 0.0), 32.0) * sparkleGain;

  for (int c = 0; c < 3; c++) {
    float offset = (float(c) - 1.0) * dispersion;
    vec3 vC = voronoi(p + norm.xy * offset, t);
    float facetEdge = smoothstep(0.02, 0.08, vC.x);
    float caustic = pow(1.0 - facetEdge, 3.0) * 2.5;
    float chVal = diff * 0.4 + caustic * 0.7 + spec * 1.2;
    if (c == 0) col.r = chVal;
    if (c == 1) col.g = chVal;
    if (c == 2) col.b = chVal;
  }

  vec3 gemTint = hsv(0.65 + hueShift + v.x * 0.3, 0.8, 1.0);
  col = col * gemTint + vec3(spec * 0.8);
  col = col / (1.0 + col * 0.5);

  gl_FragColor = vec4(col, 1.0);
}
