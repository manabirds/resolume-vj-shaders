/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "causticBoost", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.1, 0.6, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 voronoiFacets(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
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
      }
    }
  }
  return vec3(sqrt(md), normalize(mr + 0.0001));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) * 0.78539816;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (audioBass * 0.8 + 0.2);

  vec2 p = uv * cellDensity;
  vec3 vG = voronoiFacets(p, tLoop);
  vec3 vR = voronoiFacets(p + vG.yz * dispersion, tLoop);
  vec3 vB = voronoiFacets(p - vG.yz * dispersion, tLoop);

  float edge = (0.015 * causticBoost) / (vG.x + 0.035);
  vec3 normal = vec3(vG.yz, 0.45);
  vec3 lightDir = normalize(vec3(cos(tLoop), sin(tLoop), 0.8));
  float spec = pow(max(dot(normal, lightDir), 0.0), 16.0) * 1.5;

  vec3 gem = gemColor.rgb;
  if (hueShift > 0.01) {
    gem = mix(gem, gem.brg, sin(hueShift * 6.2831853) * 0.5 + 0.5);
  }

  vec3 col = vec3(vR.x * 0.5, vG.x * 0.7, vB.x * 0.9) * gem;
  col += vec3(edge) * (gem + vec3(0.5, 0.5, 1.0));
  col += vec3(spec) * (1.0 + beat * 0.8);

  float vignette = smoothstep(1.3, 0.3, length(uv));
  col *= vignette;

  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
