/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Prismatic Crystal Facets",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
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
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float audioB = pow(clamp(uAudioReact + audioBass, 0.0, 1.0), 2.5) * 0.5;

  vec2 st = uv * uScale;
  vec3 v = voronoi(st, t);
  vec3 n = normalize(vec3(-v.yz * uFacetDepth, 0.8));
  vec3 lightDir = normalize(vec3(cos(t * 0.7), sin(t * 0.7), 1.2));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 h = normalize(lightDir + viewDir);

  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(n, h), 0.0), 32.0) * (1.0 + audioB * 2.0);
  float edge = smoothstep(0.02, 0.08, v.x);

  vec3 baseCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + v.x * 6.0 + hueShift * 6.2831853);
  vec3 col = baseCol * diff * edge + vec3(spec * 1.5);
  col += vec3(0.1, 0.3, 0.8) * (1.0 - edge) * 2.0;
  gl_FragColor = vec4(col, 1.0);
}
