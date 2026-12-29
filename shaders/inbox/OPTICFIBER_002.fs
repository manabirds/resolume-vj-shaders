/*{
  "DESCRIPTION": "OPTICFIBER_002 - Full-bleed horizontal aurora optic fiber ribbon curtain v3 with flowing light beads and harmonic wave drift",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["OPTICFIBER", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uLines", "TYPE": "float", "DEFAULT": 26.0, "MIN": 12.0, "MAX": 48.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.86, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.58, 0.22, 1.0, 1.0] },
    { "NAME": "uColorSpark", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.36, 1.0] }
  ]
}*/

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Flowing horizontal wave-distorted fiber curtain (totally distinct from radial OPTICFIBER_001)
  float waveY = uv.y + 0.12 * sin(uv.x * 3.2 - t * 1.4) + 0.06 * cos(uv.x * 6.5 + t * 2.1);
  float scaledY = (waveY + 0.65) * uLines;
  float idx = floor(scaledY);
  float fy = abs(fract(scaledY) - 0.5);
  float rnd = hash11(idx * 1.91 + 4.3);
  float rnd2 = hash11(idx * 3.17 + 11.7);

  float core = exp(-fy * 32.0);
  float halo = exp(-fy * 8.5) * 0.36;

  // High-speed data packets shooting left/right along each fiber strand
  float dir = rnd2 > 0.5 ? 1.0 : -1.0;
  float pktPos = fract(uv.x * (0.55 + 0.45 * rnd) - t * dir * (0.75 + 1.1 * rnd) + rnd * 9.0);
  float pkt = exp(-pow((pktPos - 0.5) * 7.5, 2.0));
  float tip = exp(-pow((pktPos - 0.56) * 20.0, 2.0));

  vec3 strandCol = mix(uColorA.rgb, uColorB.rgb, fract(rnd + uv.x * 0.35 + t * 0.12));
  vec3 col = strandCol * (core * (0.34 + 0.92 * pkt) + halo * (0.24 + 0.58 * pkt));
  col += mix(uColorSpark.rgb, vec3(1.0), 0.52) * core * tip * (1.2 + 0.7 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
