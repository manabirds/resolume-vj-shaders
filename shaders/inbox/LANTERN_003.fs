/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "LANTERN_003: Floating Sky Lantern Drift with layered parallax warm amber and gold paper lanterns gently rising into a deep starlit indigo night sky, glowing atmospheric halos, twinkling stars, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LANTERN", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Rise Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uDensity", "LABEL": "Lantern Count", "TYPE": "float", "DEFAULT": 10.0, "MIN": 5.0, "MAX": 14.0 },
    { "NAME": "uGlowGain", "LABEL": "Lantern Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec3 gold = vec3(1.62, 1.18, 0.30);
  vec3 amber = vec3(1.62, 0.54, 0.14);
  vec3 core = vec3(1.62, 1.52, 1.12);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Starlit deep indigo gradient sky
  vec3 col = mix(vec3(0.024, 0.016, 0.048), vec3(0.006, 0.008, 0.024), smoothstep(-0.5, 0.5, uv.y));
  vec2 sg = uv * 26.0;
  float sh = hash21(floor(sg));
  col += vec3(0.85, 0.90, 1.18) * smoothstep(0.10, 0.02, length(fract(sg) - 0.5)) * step(0.90, sh) * 0.65 * hiBoost;

  float nL = floor(uDensity + 0.5);
  for (int i = 0; i < 14; i++) {
    if (float(i) >= nL) break;
    float fi = float(i);
    float depth = mix(0.45, 1.0, fi / max(nL - 1.0, 1.0));
    float speed = mix(0.14, 0.34, depth);
    float ph = fract(t * speed + hash21(vec2(fi, 3.7)));
    float lx = (hash21(vec2(fi, 9.1)) - 0.5) * 1.65 + 0.06 * sin(t * 0.9 + fi * 1.9);
    float ly = mix(-0.68, 0.68, ph);
    vec2 lp = uv - vec2(lx, ly);
    float sz = (0.032 + 0.048 * depth) * (1.0 + uAudioBass * 0.08);
    float dL = length(vec2(lp.x * 1.25, lp.y * 0.88)) - sz;
    float flick = 0.84 + 0.16 * sin(t * 4.8 + fi * 2.7);
    vec3 lCol = mix(amber, gold, depth * 0.7);
    col += lCol * exp(-max(dL, 0.0) * (24.0 / max(depth, 0.3))) * 0.55 * depth * flick * hiBoost;
    float mL = 1.0 - smoothstep(0.0, px * 2.2, dL);
    col = mix(col, mix(lCol, core, exp(-length(lp) / max(sz, 0.02) * 1.2)) * flick, mL);
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
