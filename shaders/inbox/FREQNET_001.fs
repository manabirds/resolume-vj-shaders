/*{
  "DESCRIPTION": "FREQNET_001 - Full-bleed pulsing radio-frequency mesh lattice v3 with harmonic signal nodes and traveling arcs",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["FREQNET", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 7.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.16, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 warp = uv + vec2(
    sin(uv.y * 5.0 + t * 1.4) * 0.08 * (0.65 + 0.55 * uAudioLow),
    cos(uv.x * 5.0 - t * 1.2) * 0.08 * (0.65 + 0.55 * uAudioLow)
  );
  vec2 g = warp * uFreq;
  vec2 f = abs(fract(g) - 0.5);

  float lineX = exp(-f.x * 32.0);
  float lineY = exp(-f.y * 32.0);
  float halo = (exp(-f.x * 8.0) + exp(-f.y * 8.0)) * 0.28;
  float node = exp(-length(f) * 16.0);

  float pulse = 0.5 + 0.5 * sin(length(warp) * 8.0 - t * 3.8);
  vec3 col = mix(uColorA.rgb, uColorB.rgb, pulse) * (lineX + lineY + halo) * (0.65 + 0.55 * pulse);
  col += mix(uColorGold.rgb, vec3(1.0), 0.48) * node * (0.85 + 0.75 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
