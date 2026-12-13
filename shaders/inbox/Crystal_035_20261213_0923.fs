/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Dazzling Prismatic Crystal Gem Facets",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "sparkleIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] },
    { "NAME": "causticColor", "TYPE": "color", "DEFAULT": [0.95, 0.4, 0.9, 1.0] }
  ]
}*/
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

vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

// Fast analytical Voronoi facets
vec3 voronoi(vec2 x, vec2 tCirc) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.4 * vec2(sin(o.x * 6.28 + tCirc.x), cos(o.y * 6.28 + tCirc.y));
      vec2 r = g + o - f;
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
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));
  
  // Facet normals via Voronoi gradients
  vec3 v = voronoi(uv * facetDensity, tCirc);
  vec3 N = normalize(vec3(v.yz, 0.45));
  
  // 3D Point Light & Caustic dispersion
  vec3 lightDir = normalize(vec3(tCirc.x * 0.7, tCirc.y * 0.7, 0.6));
  vec3 V = vec3(0.0, 0.0, 1.0);
  
  // RGB Chromatic Dispersion split
  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float shift = (float(c) - 1.0) * 0.04 * dispersion;
    vec3 refr = refract(-V, N, 0.75 + shift);
    float spec = pow(clamp(dot(refr, lightDir), 0.0, 1.0), 32.0);
    col[c] = spec;
  }
  
  // Specular facet highlights & gem color tint
  vec3 R = reflect(-lightDir, N);
  float diamondGlitter = pow(clamp(dot(R, V), 0.0, 1.0), 64.0) * sparkleIntensity;
  
  float facetEdges = smoothstep(0.04, 0.0, v.x);
  col += gemColor.rgb * (1.0 - v.x * 0.6) * 0.7;
  col += causticColor.rgb * facetEdges * 0.9;
  col += vec3(1.0) * diamondGlitter;
  
  // Center circular framing for clean Add/Screen overlay
  float mask = smoothstep(0.65, 0.35, length(uv));
  col *= mask;
  
  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
