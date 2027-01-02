/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KINTSUGI_003: Crimson Lacquer Maki-e Kintsugi with rich vermilion and obsidian Voronoi ceramic shards, glowing amber-gold fracture bridges, drifting gold-leaf sparkles, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KINTSUGI", "JAPANESE", "CRIMSON", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drift Speed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uCrackScale", "LABEL": "Shard Scale", "TYPE": "float", "DEFAULT": 3.8, "MIN": 2.0, "MAX": 7.5 },
    { "NAME": "uGlowGain", "LABEL": "Lacquer Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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
      o = 0.5 + 0.34 * sin(t * 0.22 + 6.2831 * o);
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
      o = 0.5 + 0.34 * sin(t * 0.22 + 6.2831 * o);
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

  vec2 p = uv * (uCrackScale - uAudioBass * 0.38);
  vec2 v = voronoiEdge(p, t);
  float edge = v.x;
  float cid = v.y;

  // Alternating vermilion lacquer & obsidian plates
  vec3 crimsonLacquer = vec3(0.24, 0.025, 0.022);
  vec3 obsidian = vec3(0.028, 0.012, 0.014);
  vec3 plate = mix(obsidian, crimsonLacquer, step(0.45, cid) * (0.65 + 0.35 * cid));
  vec3 col = plate * (0.62 + 0.38 * smoothstep(0.0, 0.14, edge));

  // Warm amber-gold glowing cracks
  float seamW = 0.032 + 0.014 * uAudioBass;
  float core = 1.0 - smoothstep(0.0, px * uCrackScale * 2.0 + seamW, edge);
  float glow = exp(-max(edge - seamW, 0.0) * 16.0);
  vec3 gold = vec3(1.58, 1.08, 0.22);
  vec3 ember = vec3(1.54, 0.36, 0.08);
  float hiBoost = 1.0 + uAudioHigh * 0.82;

  col += (gold * core * 1.25 + ember * glow * 0.48) * hiBoost;

  // Drifting Maki-e gold-leaf flakes
  vec2 fp = uv * 12.0 - vec2(t * 0.3, t * 0.45);
  vec2 fid = floor(fp);
  vec2 ff = fract(fp) - 0.5;
  float frnd = hash21(fid + 31.7);
  float flake = smoothstep(0.11, 0.02, length(ff - vec2((frnd - 0.5) * 0.4))) * step(0.76, frnd);
  col += gold * flake * (0.55 + 0.45 * sin(t * 4.5 + frnd * 6.28)) * hiBoost * 0.85;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
