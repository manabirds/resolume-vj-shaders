/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "causticBright", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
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
      o = 0.5 + 0.4 * vec2(cos(t + 6.2831853 * o.x), sin(t + 6.2831853 * o.y));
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
  
  float distMask = smoothstep(0.9, 0.1, length(uv));
  vec2 st = uv * facetScale;
  
  vec3 v = voronoi(st, t);
  vec2 norm2D = normalize(v.yz + vec2(0.001));
  vec3 n = normalize(vec3(norm2D * (1.0 - v.x), 0.6));
  
  // Light rays and caustic calculations
  vec3 lp = normalize(vec3(cos(t), sin(t), 0.8));
  float spec = pow(max(dot(reflect(-lp, n), vec3(0.0, 0.0, 1.0)), 0.0), 32.0) * specularGlow;
  float caustics = pow(1.0 - v.x, 3.5) * causticBright * (1.0 + beat * 0.8);
  
  // Prismatic dispersion on edge facets
  float edge = smoothstep(0.02, 0.1, v.x);
  vec3 gemCol = vec3(0.0);
  for (int k = 0; k < 3; k++) {
    float offset = float(k - 1) * dispersion * 0.05;
    vec3 vk = voronoi(st + n.xy * offset, t);
    gemCol[k] = pow(1.0 - vk.x, 2.0);
  }
  
  vec3 tint = hsv2rgb(vec3(fract(hueShift + v.x * 0.3 + t * 0.05), 0.75, 1.0));
  vec3 col = (gemCol * tint * 1.5 + caustics * tint + spec * vec3(1.0, 1.0, 1.0)) * distMask;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
