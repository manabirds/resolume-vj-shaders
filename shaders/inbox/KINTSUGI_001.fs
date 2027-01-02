/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KINTSUGI_001: Obsidian Porcelain Kintsugi with Voronoi fracture plates, matte dark ceramic bevel shading, razor-crisp molten gold repaired seams, subtle gold-dust sparkles, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KINTSUGI", "JAPANESE", "GOLD", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Shimmer Speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCrackScale", "LABEL": "Shard Scale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

// Returns (truePerpendicularEdgeDist, cellHash)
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
      o = 0.5 + 0.36 * sin(t * 0.25 + 6.2831 * o);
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
      o = 0.5 + 0.36 * sin(t * 0.25 + 6.2831 * o);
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

  vec2 p = uv * (uCrackScale - uAudioBass * 0.35);
  vec2 v = voronoiEdge(p, t);
  float edge = v.x;
  float cid = v.y;

  // Matte obsidian ceramic plate shading with slight bevel
  float plateTone = 0.025 + 0.028 * cid;
  float bevel = smoothstep(0.0, 0.14, edge);
  vec3 col = vec3(plateTone, plateTone * 0.96, plateTone * 1.08) * (0.6 + 0.4 * bevel);

  // Flowing molten gold along repaired crack seams
  float seamW = 0.028 + 0.012 * uAudioBass;
  float seamCore = 1.0 - smoothstep(0.0, px * uCrackScale * 2.0 + seamW, edge);
  float seamGlow = exp(-max(edge - seamW, 0.0) * 18.0);
  float shimmer = 0.65 + 0.45 * sin(p.x * 3.5 + p.y * 2.5 - t * 2.4 + cid * 6.28);

  vec3 moltenGold = vec3(1.58, 1.16, 0.24);
  vec3 whiteGold = vec3(1.62, 1.48, 0.92);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  col += moltenGold * (seamCore * 1.25 * shimmer + seamGlow * 0.52) * hiBoost;
  col += whiteGold * smoothstep(0.014, 0.0, edge) * smoothstep(0.55, 1.0, shimmer) * 0.85 * hiBoost;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
