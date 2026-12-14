/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.045, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "specularGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.85, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

vec3 voronoiFacet(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  vec2 mr;
  float md = 8.0;
  vec2 cellId;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash2(n + g);
      vec2 pt = g + 0.5 + 0.4 * vec2(cos(t + 6.2831853 * o.x), sin(t + 6.2831853 * o.y));
      vec2 r = pt - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        cellId = n + g;
      }
    }
  }
  return vec3(mr, md);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.6 + 0.4 * audioBass);

  vec2 p = uv * cellDensity;
  vec3 v = voronoiFacet(p, loopT);
  vec2 grad = normalize(v.xy + 0.0001);
  vec3 norm = normalize(vec3(-grad * (1.0 - sqrt(v.z)), 0.65));

  vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT * 1.3), 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);

  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, norm), viewDir), 0.0), 32.0) * specularGlow;

  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float shift = float(i - 1) * dispersion;
    vec3 vDisp = voronoiFacet(p + grad * shift * (1.0 + beat), loopT);
    float facetLine = smoothstep(0.02, 0.06, sqrt(vDisp.z));
    col[i] = facetLine * (0.2 + 0.8 * diff);
  }

  vec3 baseGem = hsv2rgb(vec3(fract(v.z * 1.5 + hueShift + 0.6), 0.8, 1.0));
  col *= mix(gemColor.rgb, baseGem, 0.5);
  col += vec3(spec * 1.2);
  col += baseGem * pow(1.0 - sqrt(v.z), 3.0) * 0.45 * (1.0 + beat * 0.7);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
