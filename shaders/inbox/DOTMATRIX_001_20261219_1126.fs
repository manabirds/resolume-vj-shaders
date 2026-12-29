/*{
  "DESCRIPTION": "DOTMATRIX_001 - Full-bleed festival LED dot matrix wall v3 with radial shockwave ripples and beat equalizer sweeps",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DOTMATRIX", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 26.0, "MIN": 12.0, "MAX": 48.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.88, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.16, 0.72, 1.0] },
    { "NAME": "uColorPeak", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 grid = uv * uDensity;
  vec2 cellId = floor(grid);
  vec2 cellUV = fract(grid) - 0.5;
  vec2 cellPos = (cellId + 0.5) / uDensity;

  float r = length(cellPos);
  float wave1 = 0.5 + 0.5 * sin(r * 14.0 - t * 4.2);
  float wave2 = 0.5 + 0.5 * sin(cellPos.x * 8.5 + cos(cellPos.y * 6.0 - t * 2.2) + t * 2.8);
  float sweep = 0.5 + 0.5 * sin(cellPos.x * 5.0 - t * 3.4);

  float energy = clamp(wave1 * 0.55 + wave2 * 0.45, 0.0, 1.0);
  energy = pow(energy, 1.8) * (0.68 + 0.55 * uAudioLow);

  // Beat-driven LED dot diameter with crisp glowing bulb halo
  float dotRad = mix(0.11, 0.42, energy);
  float d = length(cellUV);
  float core = 1.0 - smoothstep(dotRad * 0.65, dotRad, d);
  float halo = exp(-d * 5.2) * energy * 0.65;

  // Sparkle high-band strobes on diagonal waves
  float peakSpark = pow(max(0.0, wave1 * sweep), 5.0) * (0.6 + 0.8 * uAudioHigh);

  vec3 ledCol = mix(uColorA.rgb, uColorB.rgb, smoothstep(0.15, 0.85, wave2));
  vec3 col = ledCol * (core * (0.28 + 1.15 * energy) + halo);
  col += mix(uColorPeak.rgb, vec3(1.0), 0.45) * (core * peakSpark * 1.15);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
