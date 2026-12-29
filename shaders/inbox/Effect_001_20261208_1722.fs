/*{
  "DESCRIPTION": "Effect_001 - Full-bleed kinetic strobe shockwave & radial laser burst overlay v3 (clean replacement for broken Effect)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Effect", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRays", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 32.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.16, 0.72, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);

  // Expanding beat shockwave rings
  float ring1 = exp(-abs(fract(r * 2.2 - t * 1.4) - 0.5) * 28.0);
  float ring2 = exp(-abs(fract(r * 3.4 - t * 1.9 + 0.5) - 0.5) * 32.0);
  float halo = exp(-abs(fract(r * 2.2 - t * 1.4) - 0.5) * 7.5) * 0.42;

  // Sweeping festival laser fan rays
  float rayPhase = abs(fract((ang + t * 0.35) / 6.2831853 * uRays) - 0.5);
  float ray = exp(-rayPhase * 32.0) * (0.45 + 0.55 * sin(r * 10.0 - t * 5.0));

  // Corner diagonal cross-strobe bars
  float diag = exp(-abs(abs(uv.x) - abs(uv.y) * 1.45) * 22.0) * (0.35 + 0.65 * uAudioHigh);
  float centerFlare = exp(-r * 6.2) * (0.85 + 0.65 * uAudioLow);

  vec3 col = uColorA.rgb * (ring1 * 1.25 + halo + ray * 0.78);
  col += uColorB.rgb * (ring2 * 1.05 + diag * 0.72);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * centerFlare * 0.95;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
