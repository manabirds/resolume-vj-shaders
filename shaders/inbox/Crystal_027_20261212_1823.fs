/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Prism Diamond Caustics",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "causticGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "facetReflect", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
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
      o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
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
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 v = voronoi(uv * facetScale, t);
  vec2 grad = v.yz / (v.x + 0.001);
  vec3 norm = normalize(vec3(grad, 0.4));

  vec3 lightDir = normalize(vec3(cos(t * 1.5), sin(t * 1.5), 0.8));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  vec3 col = vec3(0.0);
  for (int c = 0; c < 3; c++) {
    float shift = (float(c) - 1.0) * dispersion;
    vec3 rVec = refract(viewDir, norm, 0.85 + shift);
    float spec = pow(max(dot(rVec, lightDir), 0.0), 32.0) * facetReflect;
    float caustic = pow(sin(v.x * 20.0 + shift * 10.0 + t * 2.0) * 0.5 + 0.5, 6.0);
    col[c] = spec + caustic * causticGlow;
  }

  float edge = smoothstep(0.0, 0.06, v.x);
  col *= edge;

  vec3 baseGem = gemColor.rgb;
  if (hueShift > 0.0) baseGem = mix(baseGem, baseGem.gbr, hueShift);
  col = col * baseGem * (1.0 + pulse * 0.7);

  float centerMask = smoothstep(1.1, 0.1, length(uv));
  col *= centerMask;
  col = clamp(col, 0.0, 1.0);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
