/*{
  "DESCRIPTION": "TORUSKNOT_001 - Full-bleed glowing braided torus-knot ribbon projection v3 with orbiting neon chase sparks",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORUSKNOT", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.14 * uAudioLow;

  // Projected (3,5) torus-knot bead ribbons
  for (int i = 0; i < 42; i++) {
    float u = float(i) / 42.0 * 6.2831853 + t * 0.45;
    float p = 3.0 * u;
    float q = 5.0 * u + t * 0.32;
    float rad = (0.34 + 0.14 * cos(q)) * beat;
    vec2 pt = vec2(rad * cos(p), rad * sin(p)) * (1.0 + 0.18 * sin(q));
    float d = length(uv - pt);
    float bead = exp(-d * 30.0);
    float halo = exp(-d * 7.8) * 0.14;
    vec3 bCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(q));
    col += bCol * (bead * 0.55 + halo);
  }

  // Soft outer orbital trace framing full canvas
  float r = length(uv);
  float outerRing = exp(-abs(r - 0.58) * 32.0) * 0.45;
  col += mix(uColorGold.rgb, uColorA.rgb, 0.4) * (outerRing + exp(-r * 6.5) * 0.42) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
