/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.01, "MAX": 0.15 },
    { "NAME": "cellDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "sparkleGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.2, 0.6, 1.0, 1.0] }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

float voronoiFacet(vec2 uv, float t) {
  vec2 g = floor(uv);
  vec2 f = fract(uv);
  float minDist = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 lattice = vec2(float(x), float(y));
      vec2 offset = hash2(g + lattice);
      vec2 pos = lattice + offset + 0.25 * vec2(cos(t + offset.x * 6.28), sin(t + offset.y * 6.28)) - f;
      minDist = min(minDist, dot(pos, pos));
    }
  }
  return sqrt(minDist);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  vec2 p = uv * cellDensity;
  float eps = 0.02;
  float fC = voronoiFacet(p, loopT);
  float fR = voronoiFacet(p + vec2(eps, 0.0), loopT);
  float fU = voronoiFacet(p + vec2(0.0, eps), loopT);
  
  vec3 N = normalize(vec3((fC - fR) / eps, (fC - fU) / eps, 0.35));
  vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 0.7));
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 3; i++) {
    float chShift = (float(i) - 1.0) * dispersion;
    vec3 rN = normalize(N + vec3(chShift, -chShift, 0.0));
    float spec = pow(max(dot(rN, lightDir), 0.0), 32.0);
    col[i] = spec * 1.3 + (1.0 - fC) * 0.3;
  }
  
  vec3 baseGem = mix(gemColor.rgb, vec3(0.8, 0.2, 1.0), sin(loopT + hueShift * 6.28) * 0.5 + 0.5);
  col *= baseGem * (1.0 + beat * 0.5);
  col += vec3(col.r + col.g + col.b) * 0.15 * sparkleGlow;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
