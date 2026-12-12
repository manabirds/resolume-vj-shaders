/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.75, 1.0, 1.0] }
  ]
}*/
vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

// Voronoi cell facet computation
vec3 voronoiFacet(vec2 uv, float loopTime) {
  vec2 n = floor(uv);
  vec2 f = fract(uv);
  float mDist = 8.0;
  vec2 mPoint = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      vec2 delta = g + 0.5 + 0.35 * sin(loopTime + 6.2831853 * o) - f;
      float d = dot(delta, delta);
      if (d < mDist) {
        mDist = d;
        mPoint = delta;
      }
    }
  }
  return vec3(mPoint, sqrt(mDist));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  float r = length(uv);
  float mask = smoothstep(0.65, 0.2, r);

  // Facet normal vector
  vec3 v = voronoiFacet(uv * facetScale, loopTime);
  vec3 normal = normalize(vec3(v.xy, 0.15));

  // Chromatic dispersion refracted light rays
  vec3 lightDir = normalize(vec3(cos(loopTime), sin(loopTime), 0.75));
  float rSpec = pow(max(dot(reflect(-lightDir, normal + vec3(dispersion, 0.0, 0.0)), vec3(0.0,0.0,1.0)), 0.0), 36.0);
  float gSpec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0,0.0,1.0)), 0.0), 36.0);
  float bSpec = pow(max(dot(reflect(-lightDir, normal - vec3(dispersion, 0.0, 0.0)), vec3(0.0,0.0,1.0)), 0.0), 36.0);

  vec3 specCol = vec3(rSpec, gSpec, bSpec) * 1.5;
  float facetEdge = 0.01 / (v.z + 0.02);

  vec3 baseCol = gemColor.rgb;
  if (hueShift > 0.0) {
    vec3 hsv = rgb2hsv(baseCol);
    hsv.x = fract(hsv.x + hueShift);
    baseCol = hsv2rgb(hsv);
  }

  vec3 col = (baseCol * (facetEdge * 0.7 + beat * 0.3) + specCol) * mask * glowIntensity;
  col = col / (1.0 + col * 0.4);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
