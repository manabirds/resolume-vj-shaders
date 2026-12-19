/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Stained Glass Faceted Voronoi",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 14.0 },
    { "NAME": "uEdgeGlow", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.3, "MAX": 3.5 },
    { "NAME": "uFacetDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#define PI 3.14159265359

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
  vec2 p = uv * uScale;
  vec2 g = floor(p);
  vec2 f = fract(p);

  float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));

  float f1 = 8.0;
  float f2 = 8.0;
  vec2 bestCell = vec2(0.0);
  vec2 bestDelta = vec2(0.0);

  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 neighbor = vec2(float(x), float(y));
      vec2 h = hash2(g + neighbor);
      vec2 pos = neighbor + 0.5 + 0.35 * vec2(cos(h.x * 6.28 + tCircle.x), sin(h.y * 6.28 + tCircle.y));
      vec2 delta = pos - f;
      float d = length(delta);
      if (d < f1) {
        f2 = f1;
        f1 = d;
        bestCell = g + neighbor;
        bestDelta = delta;
      } else if (d < f2) {
        f2 = d;
      }
    }
  }

  float borderDist = f2 - f1;
  float edge = 1.0 - smoothstep(0.01, 0.08, borderDist);
  float edgeLight = (0.015 / max(borderDist, 0.005)) * uEdgeGlow * 0.25;

  vec2 cellH = hash2(bestCell);
  vec3 cellColor = hsv2rgb(vec3(fract(0.65 + cellH.x * 0.35 + hueShift), 0.75, 0.85));
  
  float facetLight = clamp(dot(normalize(bestDelta), vec2(0.707, 0.707)) * uFacetDepth, -0.4, 0.6);
  float audioPulse = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 0.7;
  
  vec3 col = cellColor * (0.5 + facetLight + f1 * 0.3 + audioPulse);
  vec3 edgeCol = hsv2rgb(vec3(fract(0.85 + hueShift), 0.9, 1.0));
  col = mix(col, edgeCol + vec3(edgeLight), edge);

  gl_FragColor = vec4(col, 1.0);
}
