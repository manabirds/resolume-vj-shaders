/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MADCHAOS_001: Shattered Kaleido Crash with asymmetric Voronoi glass-shatter mirror scrambling spinning op-art stripes and neon acid slashes, rapid phase-invert beats, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MADCHAOS", "GLITCH", "CHAOS", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Chaos Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uShatter", "LABEL": "Glass Shards", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.5, "MAX": 10.0 },
    { "NAME": "uGlowGain", "LABEL": "Chaos Gain", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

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
  float qt = floor(t * 6.0);

  vec2 vp = uv * uShatter;
  vec2 n = floor(vp);
  vec2 f = fract(vp);
  float md = 8.0;
  vec2 mg = vec2(0.0);
  vec2 mr = vec2(0.0);
  float cellRnd = 0.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md = d;
        mr = r;
        mg = g;
        cellRnd = hash21(n + g);
      }
    }
  }
  float edge = 8.0;
  for (int y = -1; y <= 1; y++) {
    for (int x = -1; x <= 1; x++) {
      vec2 g = mg + vec2(float(x), float(y));
      vec2 o = hash22(n + g);
      vec2 r = g + o - f;
      if (dot(mr - r, mr - r) > 1e-5) {
        edge = min(edge, dot(0.5 * (mr + r), normalize(r - mr)));
      }
    }
  }

  // Violently scramble UV per glass shard
  vec2 sp = (uv + (vec2(cellRnd, fract(cellRnd * 5.7)) - 0.5) * (0.45 + uAudioBass * 0.25)) * rot2(cellRnd * 6.28 + qt * 0.4);
  float stripe = step(0.45, fract((sp.x * 10.0 + sp.y * 4.0) - t * 3.0));
  vec3 shardTint = cellRnd < 0.33 ? vec3(1.58, 0.14, 0.72) : (cellRnd < 0.66 ? vec3(0.10, 1.54, 1.48) : vec3(1.56, 1.48, 0.18));

  float crack = 1.0 - smoothstep(0.0, px * uShatter * 2.0 + 0.024, edge);
  float inv = step(0.84, fract(cellRnd * 3.1 + qt * 0.37));
  vec3 col = mix(vec3(0.014, 0.006, 0.018), shardTint, stripe * 0.88);
  col = mix(col, vec3(1.15) - col * 0.82, inv * 0.75 * (0.5 + 0.5 * uAudioHigh));
  col += vec3(1.62) * crack * (0.85 + uAudioHigh * 0.8);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
