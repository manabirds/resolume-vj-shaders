/*{
  "DESCRIPTION": "KINTSUGI v3 - Black lacquer ceramic shards repaired with glowing molten gold veins and warm pulse",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KINTSUGI", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 3.8, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec2 hash22(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uDensity;
  vec2 n = floor(p);
  vec2 f = fract(p);

  vec2 mg = vec2(0.0), mr = vec2(0.0);
  float md = 8.0;
  vec2 cid = vec2(0.0);
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.35 * sin(t * 0.25 + 6.28318 * hash22(n + g));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
        cid = n + g;
      }
    }
  }

  float edgeD = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = mg + vec2(float(i), float(j));
      vec2 o = 0.5 + 0.35 * sin(t * 0.25 + 6.28318 * hash22(n + g));
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 0.00001) {
        edgeD = min(edgeD, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }

  float vein = exp(-edgeD * 32.0);
  float molten = exp(-edgeD * 8.5) * 0.45;
  float flow = 0.6 + 0.4 * sin(t * 2.4 + uv.x * 5.0 - uv.y * 4.0);
  float seed = fract(sin(dot(cid, vec2(12.9898, 78.233))) * 43758.5453);

  vec3 lacquer = vec3(0.06, 0.05, 0.08) + vec3(0.18, 0.06, 0.05) * seed * 0.6;
  vec3 goldCore = vec3(1.0, 0.88, 0.48);
  vec3 goldWarm = vec3(0.96, 0.58, 0.14);
  vec3 col = lacquer + (goldCore * vein * 1.85 + goldWarm * molten) * flow;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
