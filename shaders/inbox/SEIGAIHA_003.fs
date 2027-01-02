/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SEIGAIHA_003: Seigaiha v4 Vermilion Festival Wave with painter-order auspicious crimson, ivory, and metallic gold wave scales rippling in diagonal celebration phase, drifting sparkling kinpaku gold-leaf dust, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEIGAIHA", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Wave Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Scale Size", "TYPE": "float", "DEFAULT": 3.6, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uGlowGain", "LABEL": "Festival Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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
  vec2 p = uv * sc + vec2(t * 0.22, t * 0.14);
  vec3 vermilion = vec3(1.52, 0.16, 0.12);
  vec3 deepRed = vec3(0.28, 0.02, 0.025);
  vec3 gold = vec3(1.62, 1.24, 0.28);
  vec3 ivory = vec3(1.58, 1.50, 1.30);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = deepRed;
  float aa = max(px * sc * 2.0, 0.012);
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
    float alt = mod(floor(cx + rIdx), 3.0);
    vec3 baseFill = alt < 1.0 ? vermilion * 0.78 : (alt < 2.0 ? deepRed * 1.65 : vec3(0.45, 0.08, 0.05));
    float rings = abs(sin(dist * 21.991 - t * 1.2 * (alt < 1.5 ? 1.0 : -1.0)));
    float arcLine = 1.0 - smoothstep(0.0, 0.24, 1.0 - rings);
    float rim = 1.0 - smoothstep(0.0, aa * 1.4, abs(dist - 0.482) - 0.011);
    vec3 scaleCol = mix(baseFill, mix(gold, ivory, smoothstep(0.35, 0.5, dist) * 0.45), arcLine * 0.92 * hiBoost);
    scaleCol += gold * rim * 1.05 * hiBoost;
    col = mix(col, scaleCol, mask);
  }

  // Sparkling gold-leaf kinpaku overlay
  vec2 gp = uv * 12.0 + vec2(-t * 0.25, t * 0.35);
  float gh = hash21(floor(gp));
  float flake = smoothstep(0.14, 0.03, length(fract(gp) - 0.5)) * step(0.84, gh);
  col += gold * flake * (0.75 + 0.35 * sin(t * 5.0 + gh * 24.0)) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
