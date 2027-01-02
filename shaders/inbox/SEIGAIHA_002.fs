/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SEIGAIHA_002: Seigaiha v4 Lacquer Gold-Indigo with true painter-order overlapping semicircular wave scales, deep midnight indigo lacquer fill, crisp metallic gold concentric crest arcs, sweeping champagne-pearl sheen, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEIGAIHA", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drift Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Wave Scale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.2, "MAX": 7.5 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float sc = uScale - uAudioBass * 0.35;
  vec2 p = uv * sc + vec2(0.0, t * 0.28);
  vec3 deepIndigo = vec3(0.018, 0.048, 0.165);
  vec3 royalBlue = vec3(0.06, 0.18, 0.48);
  vec3 gold = vec3(1.62, 1.24, 0.30);
  vec3 pearl = vec3(1.56, 1.50, 1.34);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = deepIndigo;
  float aa = max(px * sc * 2.0, 0.012);

  // True painter-order overlapping Seigaiha semicircle scales (top rows behind, lower rows in front)
  float rowH = 0.28;
  float baseRow = floor(p.y / rowH);
  for (int i = 2; i >= -2; i--) {
    float rIdx = baseRow + float(i);
    float shift = mod(rIdx, 2.0) * 0.5;
    float cx = floor(p.x + shift) - shift + 0.5;
    float cy = rIdx * rowH;
    vec2 q = vec2(p.x - cx, p.y - cy);
    float dist = length(q);
    float mask = (1.0 - smoothstep(0.5 - aa, 0.5 + aa, dist)) * smoothstep(-0.02, 0.0, q.y);
    float rings = abs(sin(dist * 25.13274));
    float arcLine = 1.0 - smoothstep(0.0, 0.22, 1.0 - rings);
    float rim = 1.0 - smoothstep(0.0, aa * 1.4, abs(dist - 0.485) - 0.010);
    float sheen = 0.55 + 0.45 * sin(cx * 0.9 - rIdx * 0.7 - t * 2.2);
    vec3 fillCol = mix(deepIndigo, royalBlue, smoothstep(0.0, 0.5, dist));
    vec3 scaleCol = mix(fillCol, mix(gold, pearl, sheen * 0.45), arcLine * 0.88 * hiBoost);
    scaleCol += gold * rim * 0.95 * hiBoost;
    col = mix(col, scaleCol, mask);
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
