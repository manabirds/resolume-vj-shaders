/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HATSUNODE_001: Sensu Folding Fan Array with layered auspicious gold, vermilion, and deep-indigo Japanese folding fans opening in hypnotic radial waves, crisp radial bamboo ribs, shimmering gold edges, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HATSUNODE", "NEWYEAR", "JAPANESE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Wave Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRibs", "LABEL": "Fan Ribs", "TYPE": "float", "DEFAULT": 18.0, "MIN": 10.0, "MAX": 30.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float nR = max(floor(uRibs + 0.5), 10.0);
  vec3 gold = vec3(1.62, 1.26, 0.30);
  vec3 vermilion = vec3(1.60, 0.18, 0.14);
  vec3 indigo = vec3(0.10, 0.16, 0.42);
  vec3 cream = vec3(1.58, 1.48, 1.22);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.015, 0.008, 0.012);

  // Overlapping tiled Japanese Sensu folding fan rows (5 rows fill full 16:9 frame)
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    vec2 q = p * 2.4;
    q.y += fi * 0.56 - 0.94;
    q.x += mod(fi, 2.0) * 0.55 + t * 0.18 * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0);
    vec2 cell = vec2(fract(q.x + 0.5) - 0.5, q.y);
    float cid = floor(q.x + 0.5);
    float r = max(length(cell), 0.0005);
    float a = atan(cell.y, cell.x);
    float openAng = 0.95 + 0.25 * sin(t * 1.6 + fi * 1.3 + cid * 0.8) + uAudioBass * 0.12;
    float fanMask = smoothstep(0.54 + px * 2.0, 0.52, r) * smoothstep(0.14, 0.16, r) * smoothstep(openAng, openAng - 0.05, abs(a - PI * 0.5));
    float rib = smoothstep(0.76, 0.94, abs(sin((a - PI * 0.5) * nR)));
    float rim = 1.0 - smoothstep(0.0, 0.024, abs(r - 0.52));
    vec3 baseC = mod(fi + cid, 3.0) < 1.0 ? vermilion * 0.85 : (mod(fi + cid, 3.0) < 2.0 ? indigo * 1.15 : gold * 0.82);
    vec3 fanCol = mix(baseC, gold, rib * 0.48) + cream * rim * 0.65 * hiBoost;
    col = mix(col, fanCol, fanMask * 0.94);
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
