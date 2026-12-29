/*{
  "DESCRIPTION": "KLEININV_001 - Full-bleed inverted Klein hyperbolic circle-packing lattice v3 with neon stained-glass edges (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KLEININV", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.2, "MAX": 4.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.78, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 z = uv * uScale;
  float kSum = 0.0;
  float minRing = 10.0;

  for (int i = 0; i < 5; i++) {
    z = abs(z);
    float d2 = max(dot(z, z), 0.08);
    if (d2 < 0.72) {
      z /= d2;
      kSum += 1.0;
    }
    z = z - vec2(0.55 + 0.08 * sin(t * 0.45 + float(i)), 0.55 + 0.08 * cos(t * 0.38));
    minRing = min(minRing, abs(length(z) - 0.42));
  }

  float core = exp(-minRing * 32.0);
  float halo = exp(-minRing * 7.8) * 0.42;
  float pulse = 0.55 + 0.45 * sin(kSum * 1.4 - t * 2.2 + length(uv) * 3.0);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, clamp(kSum * 0.22 + 0.2 * sin(t), 0.0, 1.0)) * (core * 1.28 + halo) * pulse;
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * pow(core, 2.0) * (0.65 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
