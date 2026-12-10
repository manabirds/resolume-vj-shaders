/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dazzling Prismatic Crystal Facets with chromatic dispersion",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "facetDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "innerRefract", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "gemTint", "TYPE": "color", "DEFAULT": [0.2, 0.8, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mg, mr;
  float md = 8.0;
  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      o = 0.5 + 0.45 * sin(t + 6.2831853 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if(d < md) {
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
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float bassKick = 0.15 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.2;

  float distCenter = length(uv);
  float gemMask = smoothstep(0.48 + bassKick, 0.25, distCenter);
  if (gemMask <= 0.001) {
    gl_FragColor = vec4(0.0);
    return;
  }

  vec2 p = uv * (facetDensity + bassKick * 2.0);
  vec3 v = voronoi(p, tLoop);

  vec3 N = normalize(vec3(-v.yz * innerRefract, 0.85));
  vec3 L = normalize(vec3(cos(tLoop), sin(tLoop), 0.7));
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);

  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(N, H), 0.0), 32.0) * specularGlow;
  float caustic = pow(1.0 - v.x, 3.5) * 1.8;

  vec3 dispColor = vec3(0.0);
  for(int c = 0; c < 3; c++) {
    float shift = (float(c) - 1.0) * (dispersion * 0.08);
    vec3 vDisp = voronoi(p + N.xy * shift, tLoop);
    dispColor[c] = pow(1.0 - vDisp.x, 4.0) * 1.6 + spec * (0.8 + 0.2 * float(c));
  }

  vec3 col = gemTint.rgb * (diff * 0.6 + caustic * 0.7) + dispColor * 0.85 + spec * vec3(1.0);
  col *= gemMask;

  float h = fract(hueShift + atan(uv.y, uv.x) / 6.2831853 * 0.25);
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));
  col = mix(col, col * rainbow, 0.45);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
