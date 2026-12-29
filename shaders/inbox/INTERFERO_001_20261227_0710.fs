/*{
  "DESCRIPTION": "INTERFERO_001_20261227_0710 - Full-bleed 4-source orbital optical wave interference moire v3 with prismatic fringes and sweeping phase glow",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["INTERFERO", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uFreq", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.84, 0.16, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.28, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Four smoothly orbiting coherent wave emitters
  vec2 s1 = vec2(cos(t * 0.62), sin(t * 0.48)) * 0.42;
  vec2 s2 = vec2(cos(t * 0.51 + 2.09), sin(t * 0.68 + 1.57)) * 0.46;
  vec2 s3 = vec2(cos(-t * 0.44 + 4.18), sin(-t * 0.57 + 3.14)) * 0.38;
  vec2 s4 = vec2(sin(t * 0.37) * 0.26, cos(t * 0.41) * 0.22);

  float fLive = uFreq * (1.0 + 0.08 * sin(t * 0.65) + 0.06 * uAudioLow);

  float w1 = sin(length(uv - s1) * fLive - t * 3.1);
  float w2 = sin(length(uv - s2) * (fLive * 1.06) - t * 2.7);
  float w3 = sin(length(uv - s3) * (fLive * 0.92) - t * 3.5);
  float w4 = sin(length(uv - s4) * (fLive * 1.14) - t * 2.2);

  // Chromatic phase interference channels for rich prismatic moire fringes
  float sumR = (w1 + w2 + w3) * 0.3333;
  float sumG = (w2 + w3 + w4) * 0.3333;
  float sumB = (w1 + w3 + w4) * 0.3333;

  float ridgeR = exp(-abs(sumR) * 18.0);
  float ridgeG = exp(-abs(sumG) * 18.0);
  float ridgeB = exp(-abs(sumB) * 18.0);
  float haloAll = exp(-abs((w1 + w2 + w3 + w4) * 0.25) * 6.0) * 0.36;

  // Bright constructive interference antinode peaks
  float peakHot = pow(max(0.0, (w1 + w2 + w3 + w4) * 0.25), 4.0) * (0.85 + 0.65 * uAudioHigh);

  vec3 fringe = uColorA.rgb * (ridgeG * 0.85 + ridgeB * 0.55)
              + uColorB.rgb * (ridgeR * 0.85 + ridgeB * 0.65)
              + mix(uColorA.rgb, uColorB.rgb, 0.5) * haloAll;

  vec3 col = fringe * 1.15 + mix(uColorGold.rgb, vec3(1.0), 0.45) * peakHot * 1.25;

  // Subtle glowing emitter beacons
  float beacon = exp(-length(uv - s1) * 14.0) + exp(-length(uv - s2) * 14.0)
               + exp(-length(uv - s3) * 14.0) + exp(-length(uv - s4) * 14.0);
  col += mix(uColorA.rgb, vec3(1.0), 0.5) * beacon * 0.55;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.26);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
