/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.07, "MIN": 0.01, "MAX": 0.2 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.75, 1.0, 1.0] },
    { "NAME": "facetReflect", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec3 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      vec2 pos = g + 0.5 + 0.45 * sin(t + 6.2831853 * o);
      vec2 r = pos - f;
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
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float t = loopTime * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec2 st = uv * cellDensity;
  vec3 vR = voronoi(st + vec2(dispersion, 0.0), t);
  vec3 vG = voronoi(st, t);
  vec3 vB = voronoi(st - vec2(dispersion, 0.0), t);

  vec3 n = normalize(vec3(vG.yz, 0.25));
  vec3 lightDir = normalize(vec3(cos(t * 1.5) * 0.8, sin(t * 1.5) * 0.8, 0.7));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 halfDir = normalize(lightDir + viewDir);

  float spec = pow(max(dot(n, halfDir), 0.0), 40.0) * facetReflect;
  float edge = smoothstep(0.08, 0.02, vG.x);

  float mask = smoothstep(1.1, 0.2, length(uv));
  vec3 col = vec3(vR.x, vG.x, vB.x) * 0.65 * gemColor.rgb;
  col += vec3(1.0, 0.9, 0.95) * spec * (1.2 + beat * 0.8);
  col += gemColor.rgb * edge * sparkleGlow * 1.4;
  col *= mask;
  col = col / (1.0 + col * 0.35);

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
