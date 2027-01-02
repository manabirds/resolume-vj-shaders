/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "SEIGAIHA_004: Cyber-Neon Seigaiha Ripple with dark ultraviolet obsidian lacquer, overlapping wave scales glowing in electric cyan, magenta, and aqua sonar rings pulsing radially from the center, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEIGAIHA", "JAPANESE", "CYBER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Wave Scale", "TYPE": "float", "DEFAULT": 4.4, "MIN": 2.4, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  float sc = uScale - uAudioBass * 0.4;
  vec2 p = uv * sc;
  vec3 voidBase = vec3(0.010, 0.008, 0.026);
  vec3 cyan = vec3(0.14, 1.56, 1.66);
  vec3 magenta = vec3(1.62, 0.16, 0.96);
  vec3 aqua = vec3(0.24, 1.62, 1.15);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = voidBase;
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
    float sonar = 0.5 + 0.5 * sin(length(vec2(cx, cy)) * 1.4 - t * 3.8);
    vec3 arcCol = mix(cyan, magenta, smoothstep(0.15, 0.85, sonar));
    float rings = abs(sin(dist * 25.13274));
    float arcLine = 1.0 - smoothstep(0.0, 0.18, 1.0 - rings);
    float rim = 1.0 - smoothstep(0.0, aa * 1.4, abs(dist - 0.485) - 0.010);
    vec3 scaleCol = voidBase + arcCol * (arcLine * (0.42 + 0.85 * sonar) + rim * 1.15) * hiBoost;
    scaleCol += aqua * (1.0 - smoothstep(0.0, 0.14, dist)) * sonar * 0.45;
    col = mix(col, scaleCol, mask);
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
