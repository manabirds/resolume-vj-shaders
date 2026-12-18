/*{
  "ISFVSN": "2.0",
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
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audio = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5);

  vec2 p = uv * uScale;
  vec2 ip = floor(p);
  vec2 fp = fract(p);

  float f1 = 8.0;
  float f2 = 8.0;
  vec2 nearestC = vec2(0.0);
  vec2 nearestID = vec2(0.0);

  for(int j = -1; j <= 1; j++) {
    for(int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 h = hash2(ip + g);
      vec2 c = g + 0.5 + 0.35 * vec2(cos(t + h.x * 6.28318), sin(t + h.y * 6.28318));
      float d = length(fp - c);
      if(d < f1) {
        f2 = f1;
        f1 = d;
        nearestC = c;
        nearestID = ip + g;
      } else if(d < f2) {
        f2 = d;
      }
    }
  }

  float borderDist = max(0.0, f2 - f1);
  float edge = 0.04 / (borderDist + 0.015) * uEdgeGlow;
  vec2 delta = fp - nearestC;
  float facet = 0.5 + 0.5 * dot(normalize(delta + vec2(0.001)), vec2(0.707, 0.707));
  facet = mix(1.0, facet, uFacetDepth);

  vec3 baseCol = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + nearestID.x * 0.7 + nearestID.y * 0.4 + hueShift * 6.28318);
  baseCol *= (0.3 + 0.7 * facet);

  vec3 edgeCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.2, 0.8), 0.5 + 0.5 * sin(t * 2.0 + f1 * 4.0));
  vec3 col = baseCol * 0.6 + edgeCol * edge * (1.0 + audio * 2.0);
  col += vec3(0.9, 0.95, 1.0) * pow(clamp(edge * 0.2, 0.0, 1.0), 3.0);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
