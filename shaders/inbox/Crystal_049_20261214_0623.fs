/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal Facet Overlay",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 45.0, "MIN": 10.0, "MAX": 80.0 },
    { "NAME": "facetEdgeGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemTint", "TYPE": "color", "DEFAULT": [0.2, 0.7, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  float md = 8.0;
  vec2 mr, mg;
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
  return vec3(mr, sqrt(md));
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 p = uv * scale;
  vec3 v = voronoiFacets(p, t * 0.5);

  vec3 norm = normalize(vec3(v.xy, 0.25));
  vec3 lPos = vec3(cos(t) * 1.2, sin(t) * 0.8, 0.7);
  vec3 lDir = normalize(lPos - vec3(uv, 0.0));
  vec3 vDir = vec3(0.0, 0.0, 1.0);

  float edge = smoothstep(0.48, 0.5, v.z) + smoothstep(0.05, 0.0, v.z);

  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float shift = (float(i) - 1.0) * dispersion;
    vec3 ref = refract(-vDir, normalize(norm + vec3(shift, -shift, 0.0)), 0.65);
    vec3 h = normalize(lDir + vDir + ref * 0.5);
    float spec = pow(max(dot(norm, h), 0.0), specularPower);
    col[i] = spec * (1.2 + beat * 0.8) + (ref.x * 0.2 + 0.2);
  }

  col *= gemTint.rgb * 1.5;
  col += vec3(0.8, 0.9, 1.0) * edge * facetEdgeGlow;
  col *= smoothstep(1.3, 0.3, length(uv));

  vec3 hsv = rgb2hsv(col);
  hsv.x = fract(hsv.x + hueShift);
  col = hsv2rgb(hsv);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
