/*{
  "DESCRIPTION": "APOLLONIAN_001_20261218_0925 - Full-bleed high-contrast Apollonian circle-inversion fractal gasket v3 with razor-sharp glowing rims and breathing phase drift",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["APOLLONIAN", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.72, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uZoom", "TYPE": "float", "DEFAULT": 1.18, "MIN": 0.6, "MAX": 2.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.18, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.90, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.68, 0.16, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.24, 1.0] }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dual continuous motion: slow global rotation + gentle breathing zoom
  vec2 p = rot2(t * 0.20) * (uv * uZoom * (1.0 - 0.07 * sin(t * 0.70)));

  // Animated Apollonian circle-inversion distance estimator
  float scale = 1.0;
  float minTrap = 1e5;
  float iterHue = 0.0;
  float kBase = 1.08 + 0.08 * sin(t * 0.60) + 0.04 * uAudioLow;

  for (int i = 0; i < 5; i++) {
    p = -1.0 + 2.0 * fract(0.5 * p + 0.5);
    float r2 = dot(p, p);
    float k = kBase / max(r2, 0.10);
    p *= k;
    scale *= k;

    // Track thin geometric ring edge without over-accumulating glow
    float dRing = abs(sqrt(r2) - 0.88) / max(scale, 1.0);
    if (dRing < minTrap) {
      minTrap = dRing;
      iterHue = float(i) * 0.42 + r2 * 0.25;
    }
  }

  float dEdge = (0.25 * abs(p.y)) / max(scale, 1.0);
  float d = minTrap;

  // High-contrast crisp filigree rim + tight halo (keeps nested circles deep black)
  float core = exp(-d * 340.0);
  float halo = exp(-d * 68.0) * 0.44;
  float wide = exp(-d * 18.0) * 0.12;

  // Traveling rim light wave sweeping across the fractal geometry
  float ang = atan(uv.y, uv.x);
  float rUv = length(uv);
  float sweep = 0.35 + 0.65 * sin(rUv * 6.5 - t * 2.1 + ang * 2.0);
  float pulse = pow(max(0.0, sin(iterHue * 3.8 - t * 2.4 + rUv * 4.0)), 6.0);

  float colPhase = 0.5 + 0.5 * sin(iterHue * 2.0 - t * 0.85 + rUv * 2.0);
  vec3 baseCol = mix(uColorA.rgb, uColorB.rgb, colPhase);
  vec3 col = baseCol * (core * 1.35 + halo + wide) * (0.58 + 0.72 * sweep);
  col += mix(uColorGold.rgb, vec3(1.0), 0.38) * (core + halo * 0.5) * pulse * (0.85 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.28 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.24);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
