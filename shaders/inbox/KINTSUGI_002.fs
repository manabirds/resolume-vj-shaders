/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KINTSUGI_002: Indigo Porcelain Silver-Seam Kintsugi (Gintsugi) with deep Arita indigo Voronoi ceramic shards, glowing liquid silver and cyan fracture seams, tranquil sweeping specular sheen, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KINTSUGI", "JAPANESE", "SILVER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sheen Speed", "TYPE": "float", "DEFAULT": 0.82, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCrackScale", "LABEL": "Shard Scale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.5, "MAX": 9.0 },
    { "NAME": "uGlowGain", "LABEL": "Silver Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

vec2 hash22(vec2 p) {
  float n = sin(dot(p, vec2(127.1, 311.7))) * 43758.5453;
  return fract(vec2(n, n * 1.2154));
}

vec2 voronoiEdge(vec2 p, float t) {
  vec2 n = floor(p);
  vec2 f = fract(p);
  vec2 mg = vec2(0.0);
  vec2 mr = vec2(0.0);
  vec2 cid = vec2(0.0);
  float md = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.38 * sin(t * 0.18 + 6.2831 * o);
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
  md = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = mg + vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.38 * sin(t * 0.18 + 6.2831 * o);
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 1e-5) {
        md = min(md, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }
  return vec2(md, hash21(cid));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (uCrackScale - uAudioBass * 0.35) + vec2(0.0, t * 0.12);
  vec2 v = voronoiEdge(p, t);
  float edge = v.x;
  float cid = v.y;

  // Deep porcelain indigo-blue glazed plates
  vec3 indigo = mix(vec3(0.014, 0.032, 0.088), vec3(0.028, 0.068, 0.155), cid);
  float glaze = smoothstep(0.0, 0.16, edge);
  vec3 col = indigo * (0.58 + 0.42 * glaze);

  // Subtle tranquil sheen sweeping diagonally
  float sheen = smoothstep(0.25, 0.0, abs(fract((uv.x - uv.y) * 0.65 - t * 0.22) - 0.5));
  col += vec3(0.08, 0.18, 0.32) * sheen * glaze * 0.45;

  // Liquid silver & pale cyan repaired seams
  float seamW = 0.022 + 0.010 * uAudioBass;
  float core = 1.0 - smoothstep(0.0, px * uCrackScale * 2.0 + seamW, edge);
  float glow = exp(-max(edge - seamW, 0.0) * 20.0);
  vec3 silver = vec3(1.42, 1.50, 1.62);
  vec3 iceCyan = vec3(0.32, 1.18, 1.58);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  col += (silver * core * (0.9 + 0.45 * sheen) + iceCyan * glow * 0.48) * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
