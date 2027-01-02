/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "LANTERN_002: Chochin Festival Canopy with curved overhead festival cables lined with swaying ribbed vermilion and amber paper lanterns, flickering warm candle cores, deep shrine twilight sky, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LANTERN", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Sway Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRows", "LABEL": "Cable Rows", "TYPE": "float", "DEFAULT": 3.0, "MIN": 2.0, "MAX": 4.0 },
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

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 vermilion = vec3(1.62, 0.22, 0.12);
  vec3 amber = vec3(1.62, 1.06, 0.24);
  vec3 warmCore = vec3(1.62, 1.48, 0.96);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  vec3 col = vec3(0.012, 0.008, 0.022);

  float nR = floor(uRows + 0.5);
  for (int r = 0; r < 4; r++) {
    if (float(r) >= nR) break;
    float fr = float(r);
    float baseY = 0.34 - fr * 0.28;
    float sag = -0.09 * (1.0 - min(uv.x * uv.x * 1.4, 1.0));
    float cableY = baseY + sag;
    float dCable = abs(uv.y - cableY) - 0.003;
    col = mix(col, vec3(0.04, 0.03, 0.03), 1.0 - smoothstep(0.0, px * 2.0, dCable));

    float spacing = 0.26;
    float lx = mod(uv.x + spacing * 0.5 + fr * 0.11, spacing) - spacing * 0.5;
    float id = floor((uv.x + spacing * 0.5 + fr * 0.11) / spacing) + fr * 13.0;
    float sway = 0.018 * sin(t * 1.6 + id * 1.7) * (1.0 + uAudioBass * 0.6);
    vec2 lp = vec2(lx - sway, uv.y - (cableY - 0.088));
    float dLan = length(vec2(lp.x * 1.15, lp.y * 0.85)) - 0.068;
    float mLan = 1.0 - smoothstep(0.0, px * 2.2, dLan);
    float rib = 0.72 + 0.28 * sin(lp.y * 92.0);
    float flick = 0.82 + 0.18 * sin(t * 5.2 + id * 3.1);
    float cellFade = smoothstep(spacing * 0.50, spacing * 0.22, abs(lx));
    vec3 lCol = mod(id, 2.0) < 0.5 ? vermilion : amber;
    vec3 body = mix(lCol * rib, warmCore, exp(-length(lp) * 18.0) * 0.85) * flick;
    // Top & bottom dark lacquer chochin end caps
    float dCap = max(abs(lp.x) - 0.026, abs(abs(lp.y) - 0.078) - 0.009);
    float mCap = 1.0 - smoothstep(0.0, px * 2.0, dCap);
    col += lCol * exp(-max(dLan, 0.0) * 28.0) * 0.58 * flick * cellFade * hiBoost;
    col = mix(col, body * hiBoost, mLan);
    col = mix(col, vec3(0.03, 0.018, 0.015), mCap);
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
