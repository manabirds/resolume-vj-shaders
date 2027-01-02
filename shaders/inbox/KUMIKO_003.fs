/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KUMIKO_003: Cyber-Kumiko Sapphire & Silver with dark indigo lacquer base, razor-sharp brushed silver asanoha-kumiko star joinery, electric cyan and sapphire radial pulse waves, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KUMIKO", "JAPANESE", "CYBER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Lattice Scale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.2, "MAX": 8.0 },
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

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float sc = uScale - uAudioBass * 0.4;
  vec2 p = uv * sc;
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 ia = floor(p / r);
  vec2 ib = floor((p - h) / r);
  bool useA = dot(a, a) < dot(b, b);
  vec2 gv = useA ? a : b;
  vec2 id = useA ? ia * 2.0 : ib * 2.0 + vec2(1.0);

  // 6-fold radial kumiko star lines inside each hex
  float hd = hexDist(gv);
  float d0 = abs(gv.y);
  float d1 = abs(gv.y * 0.5 + gv.x * 0.8660254);
  float d2 = abs(gv.y * 0.5 - gv.x * 0.8660254);
  float dStar = min(d0, min(d1, d2));
  float dOuter = abs(hd - 0.5);
  float dSub = abs(hd - 0.30);

  float radPulse = 0.5 + 0.5 * sin(length(uv) * 14.0 - t * 3.8);
  float cellBeat = smoothstep(0.45, 0.95, sin(length(id) * 0.45 - t * 2.4));
  vec3 silver = vec3(1.42, 1.52, 1.66);
  vec3 cyan = vec3(0.14, 1.52, 1.66);
  vec3 sapphire = vec3(0.16, 0.38, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  float lw = max(px * sc * 2.0, 0.016);
  float edgeLine = 1.0 - smoothstep(0.0, lw, min(dOuter, min(dStar, dSub)) - 0.010);
  float glowLine = exp(-min(dOuter, dStar) * 26.0) * 0.72;

  vec3 col = vec3(0.008, 0.014, 0.036);
  col += mix(sapphire, cyan, radPulse) * (0.14 + 0.38 * cellBeat) * (1.0 - smoothstep(0.28, 0.48, hd));
  col += mix(cyan, silver, 0.45 + 0.45 * radPulse) * (edgeLine * 1.15 + glowLine) * hiBoost;
  col += silver * (1.0 - smoothstep(0.02, 0.06, length(gv))) * cellBeat * 0.95 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
