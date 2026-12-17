/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec2 hash2(vec2 p) {
  return fract(sin(vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)))) * 43758.5453);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float tau = 6.2831853;
  float t = loopProg * tau;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 st = uv * uScale;
  vec2 i_st = floor(st);
  vec2 f_st = fract(st);

  float f1 = 8.0;
  float f2 = 8.0;
  vec2 minP = vec2(0.0);
  vec2 cellId = vec2(0.0);

  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 rnd = hash2(i_st + neighbor);
      vec2 jitter = 0.38 * vec2(cos(t + rnd.x * tau), sin(t + rnd.y * tau));
      vec2 p = neighbor + 0.5 + jitter - f_st;
      float d = length(p);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        minP = p;
        cellId = i_st + neighbor;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }

  float edgeDist = f2 - f1;
  float edgeGlow = (0.035 * uEdgeGlow) / (edgeDist + 0.025);
  vec3 edgeCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.1, 0.7), 0.5 + 0.5 * sin(cellId.x + t));

  float cellHue = fract(sin(dot(cellId, vec2(12.9898, 78.233))) * 43758.5453 + hueShift);
  vec3 baseCol = hsv2rgb(vec3(0.65 + 0.25 * cellHue, 0.75, 0.35));

  vec3 facetNormal = normalize(vec3(-minP * uFacetDepth, 0.45));
  vec3 lightDir = normalize(vec3(tCircle.x, tCircle.y, 0.8));
  float diff = clamp(dot(facetNormal, lightDir), 0.15, 1.0);
  float spec = pow(clamp(dot(reflect(-lightDir, facetNormal), vec3(0.0, 0.0, 1.0)), 0.0, 1.0), 16.0);

  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) + pow(clamp(audioMed, 0.0, 1.0), 2.0);
  vec3 interior = baseCol * diff + spec * 0.4 + (1.0 - f1) * 0.25 * vec3(0.3, 0.5, 0.9);
  interior += midPulse * 0.45 * edgeCol;

  vec3 col = interior + edgeCol * edgeGlow;
  col = col / (1.0 + col * 0.6);
  gl_FragColor = vec4(col, 1.0);
}
