/*{
  "DESCRIPTION": "ASTROLABE_001 - Full-bleed celestial golden astrolabe instrument v3 with rotating degree ticks and starlight ecliptic rings (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ASTROLABE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.28, 1.0] },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.06, 0.94, 1.0, 1.0] },
    { "NAME": "uColorViolet", "TYPE": "color", "DEFAULT": [0.68, 0.22, 1.0, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  // Nested celestial rings framed cleanly inside viewport height
  float ring1 = exp(-abs(r - 0.46) * 52.0) + exp(-abs(r - 0.46) * 10.0) * 0.36;
  float ring2 = exp(-abs(r - 0.34) * 58.0) + exp(-abs(r - 0.34) * 12.0) * 0.28;
  float ring3 = exp(-abs(r - 0.20) * 62.0) + exp(-abs(r - 0.20) * 14.0) * 0.25;
  float ringOuter = exp(-abs(r - 0.68) * 42.0) * 0.72;

  // Rotating engraved degree ticks
  float ticksOuter = exp(-abs(fract((ang + t * 0.18) / 6.2831853 * 72.0) - 0.5) * 18.0)
                   * exp(-abs(r - 0.46) * 26.0);
  float ticksInner = exp(-abs(fract((ang - t * 0.26) / 6.2831853 * 24.0) - 0.5) * 14.0)
                   * exp(-abs(r - 0.34) * 22.0);

  // Offset tilted ecliptic ring
  vec2 eclOff = vec2(cos(t * 0.28), sin(t * 0.28)) * 0.08;
  float ecliptic = exp(-abs(length(uv - eclOff) - 0.39) * 46.0);

  // 8-point compass radial rays extending full bleed
  float spokes = exp(-abs(fract((ang + t * 0.12) / 6.2831853 * 8.0) - 0.5) * 38.0)
               * (0.35 + 0.65 * exp(-r * 1.4));

  float sunCore = exp(-r * 8.5) * (0.85 + 0.55 * uAudioLow);

  vec3 col = uColorGold.rgb * (ring1 + ticksOuter * 0.85 + ecliptic * 0.9 + sunCore);
  col += uColorCyan.rgb * (ring2 + ticksInner * 0.9 + spokes * 0.55 + ringOuter);
  col += uColorViolet.rgb * (ring3 + exp(-abs(r - 0.56) * 16.0) * 0.38) * (0.75 + 0.45 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
