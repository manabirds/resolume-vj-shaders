/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KUMIKO_002: Kumiko v4 Lantern Shoji Lattice with crisp beveled hexagonal hinoki wood joinery, integer-indexed zero-jitter cells, inner goma-star cross ribs, sweeping warm amber and vermilion shoji paper backlight, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KUMIKO", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sweep Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Lattice Scale", "TYPE": "float", "DEFAULT": 3.8, "MIN": 2.0, "MAX": 7.5 },
    { "NAME": "uGlowGain", "LABEL": "Lantern Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  float sc = uScale - uAudioBass * 0.35;
  vec2 p = uv * sc + vec2(t * 0.12, 0.0);
  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 ia = floor(p / r);
  vec2 ib = floor((p - h) / r);
  bool useA = dot(a, a) < dot(b, b);
  vec2 gv = useA ? a : b;
  vec2 id = useA ? ia * 2.0 : ib * 2.0 + vec2(1.0);
  float rnd = hash21(id);

  float hd = hexDist(gv);
  float d0 = abs(gv.x);
  float d1 = abs(gv.x * 0.5 + gv.y * 0.8660254);
  float d2 = abs(gv.x * 0.5 - gv.y * 0.8660254);
  float dSpoke = min(d0, min(d1, d2));
  float dOuter = abs(hd - 0.5);
  float dInner = abs(hd - 0.25);
  float dWood = min(dOuter, min(dSpoke * 0.9, dInner));

  float lw = max(px * sc * 2.2, 0.018);
  float woodMask = 1.0 - smoothstep(0.0, lw, dWood - 0.014);
  float woodRim = exp(-dWood * 28.0);

  // Warm shoji lantern sweep across cells
  float sweep = 0.5 + 0.5 * sin((id.x * 0.35 + id.y * 0.25) - t * 2.0 + rnd * 1.8);
  float paperTex = 0.92 + 0.08 * sin(p.x * 28.0 + p.y * 19.0);
  vec3 amber = vec3(1.62, 0.98, 0.26);
  vec3 vermilion = vec3(1.56, 0.24, 0.14);
  vec3 goldWood = vec3(1.42, 1.06, 0.36);
  vec3 shoji = mix(vermilion * 0.65, amber, smoothstep(0.2, 0.85, sweep)) * (0.28 + 0.72 * sweep) * paperTex;
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = mix(shoji * hiBoost, vec3(0.14, 0.07, 0.025) + goldWood * woodRim * 0.58 * hiBoost, woodMask);
  col += goldWood * (1.0 - smoothstep(0.0, lw, abs(hd - 0.25) - 0.012)) * 0.42 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
