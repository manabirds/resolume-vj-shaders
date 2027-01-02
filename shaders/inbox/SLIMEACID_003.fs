/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SLIMEACID_003: Biohazard Mycelium Network with crawling organic fungal hyphae branches in radioactive amber/lime spreading over dark cracked asphalt with pulsing spore nodes, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SLIMEACID", "HORROR", "ACID", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Growth Speed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSpread", "LABEL": "Branch Density", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uGlowGain", "LABEL": "Spore Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Slightly warped coordinates for organic creeping hyphae
  vec2 warp = vec2(sin(uv.y * 8.0 - t * 0.8), cos(uv.x * 8.0 + t * 0.7)) * 0.045;
  vec2 p = (uv + warp) * (uSpread - uAudioBass * 0.45);
  vec2 n = floor(p);
  vec2 f = fract(p);

  float md = 8.0;
  vec2 mg = vec2(0.0);
  vec2 mr = vec2(0.0);
  float cid = 0.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.36 * sin(t * 0.45 + 6.2831 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
        cid = hash21(n + g);
      }
    }
  }
  float edge = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = mg + vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.36 * sin(t * 0.45 + 6.2831 * o);
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 1e-5) {
        edge = min(edge, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }

  float node = smoothstep(0.11, 0.02, sqrt(max(md, 0.0)));
  float pulse = 0.55 + 0.45 * sin(t * 3.4 - length(uv) * 7.0 + cid * 6.28);
  float hyphae = (1.0 - smoothstep(0.0, px * uSpread * 2.0 + 0.032, edge)) * pulse;

  vec3 col = vec3(0.012, 0.012, 0.010);
  vec3 acidAmber = vec3(1.56, 0.96, 0.12);
  vec3 radLime = vec3(0.42, 1.60, 0.18);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  col += mix(radLime, acidAmber, pulse) * (hyphae * 1.1 + exp(-edge * 16.0) * 0.42) * hiBoost;
  col += acidAmber * node * (0.75 + 0.45 * sin(t * 6.0 + cid * 12.0)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
