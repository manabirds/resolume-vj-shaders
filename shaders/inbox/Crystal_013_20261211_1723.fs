/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.1, 0.6, 1.0, 1.0] }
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
      vec2 r = g + 0.5 + 0.35 * sin(t + 6.2831853 * o) - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
      }
    }
  }
  return vec3(sqrt(md), normalize(mr));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = fract(TIME * speed * 0.125 + phase) * 6.2831853;
  float mask = smoothstep(0.9, 0.2, length(uv));

  vec3 v = voronoi(uv * facetDensity, t);
  vec3 N = normalize(vec3(v.yz, 0.6));

  vec3 R_r = refract(vec3(0.0, 0.0, -1.0), N, 0.75 - dispersion);
  vec3 R_g = refract(vec3(0.0, 0.0, -1.0), N, 0.75);
  vec3 R_b = refract(vec3(0.0, 0.0, -1.0), N, 0.75 + dispersion);

  vec3 col;
  col.r = sin(R_r.x * 6.0 + t + hueShift * 6.28) * 0.5 + 0.5;
  col.g = sin(R_g.y * 6.0 + t + hueShift * 6.28 + 2.0) * 0.5 + 0.5;
  col.b = sin(R_b.x * 6.0 + t + hueShift * 6.28 + 4.0) * 0.5 + 0.5;
  col *= gemColor.rgb * 1.5;

  float edge = smoothstep(0.08, 0.0, abs(v.x - 0.35));
  col += vec3(edge * 1.4) * gemColor.rgb;

  float spec = pow(max(dot(reflect(vec3(0.0, 0.0, 1.0), N), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
  col += vec3(spec * 1.8) * (1.0 + audioBass * 0.8);
  col *= mask * glowIntensity;

  col = col / (1.0 + col * 0.5);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
