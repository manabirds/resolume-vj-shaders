/*{
  "DESCRIPTION": "Optical_001 - Full-bleed crisp optical moire sunburst interference lattice v3 (clean replacement for broken Optical)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Optical", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 22.0, "MIN": 10.0, "MAX": 40.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.84, 0.22, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.36, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 c1 = vec2(sin(t * 0.42) * 0.16, cos(t * 0.33) * 0.10);
  vec2 c2 = -c1;
  float r1 = length(uv - c1);
  float r2 = length(uv - c2);
  float a1 = atan(uv.y - c1.y, uv.x - c1.x);
  float a2 = atan(uv.y - c2.y, uv.x - c2.x);

  float g1 = 0.5 + 0.5 * sin(r1 * uFreq - t * 2.4 + a1 * 6.0);
  float g2 = 0.5 + 0.5 * sin(r2 * uFreq - t * 2.4 - a2 * 6.0);
  float moire = pow(g1 * g2, 2.2);
  float ring = exp(-abs(fract(r1 * 5.0 - t * 1.2) - 0.5) * 28.0) * 0.48;

  vec3 col = mix(uColorA.rgb, uColorB.rgb, g1) * (moire * 1.45 + ring);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * pow(moire, 3.0) * (0.65 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
