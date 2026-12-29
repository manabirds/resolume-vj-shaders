/*{
  "DESCRIPTION": "SHATTER v3 - Crystalline Voronoi shard fractures with chromatic seam bursts and floating prism tilt",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHATTER", "Crystal", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.28, 0.62)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uDensity;

  vec2 n = floor(p);
  vec2 f = fract(p);

  vec2 mg = vec2(0.0), mr = vec2(0.0);
  float md = 8.0;
  vec2 cellId = vec2(0.0);

  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.42 * sin(t * 0.9 + 6.28318 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
        cellId = n + g;
      }
    }
  }

  float edgeDist = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = mg + vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.42 * sin(t * 0.9 + 6.28318 * o);
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 0.00001) {
        edgeDist = min(edgeDist, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }

  float seed = fract(sin(dot(cellId, vec2(12.9898, 78.233))) * 43758.5453);
  float crack = exp(-edgeDist * 34.0);
  float rimGlow = exp(-edgeDist * 8.5) * 0.55;
  float sheen = pow(max(0.0, 0.5 + 0.5 * sin((uv.x * 5.0 - uv.y * 4.0) + seed * 6.28318 + t * 1.4)), 4.0);
  float pulse = 0.65 + 0.35 * sin(t * 2.1 + seed * 9.0 + length(uv) * 2.5);

  vec3 shardCol = pal(seed * 0.6 + length(uv) * 0.25 + t * 0.08);
  vec3 seamCol = pal(0.52 + t * 0.14 - edgeDist * 0.8);
  vec3 col = shardCol * (0.22 + 0.48 * sheen) * pulse + seamCol * (crack * 1.6 + rimGlow);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
