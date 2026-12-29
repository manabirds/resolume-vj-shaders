/*{
  "DESCRIPTION": "POINCARE_001 - Full-bleed hyperbolic Poincare geodesic arc mandala v3 with glowing modular circles (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POINCARE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uFolds", "TYPE": "float", "DEFAULT": 7.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.84, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 z = uv * 1.15;
  float r = length(z);
  float fold = 0.0;

  // Iterative hyperbolic circle inversion folds
  for (int i = 0; i < 4; i++) {
    float ang = atan(z.y, z.x) + t * (0.14 - 0.03 * float(i));
    float seg = 6.2831853 / max(uFolds, 4.0);
    ang = abs(mod(ang + seg * 0.5, seg) - seg * 0.5);
    z = vec2(cos(ang), sin(ang)) * length(z);
    vec2 c = vec2(0.82, 0.0);
    vec2 dz = z - c;
    float d2 = max(dot(dz, dz), 0.04);
    if (d2 < 0.38) {
      z = c + dz * (0.38 / d2);
      fold += 1.0;
    }
  }

  float arc = exp(-abs(fract(length(z) * 2.8 - t * 0.9) - 0.5) * 26.0);
  float halo = exp(-abs(fract(length(z) * 2.8 - t * 0.9) - 0.5) * 7.2) * 0.42;
  float boundary = exp(-abs(r - 0.47) * 44.0) * 0.85;

  vec3 col = mix(uColorA.rgb, uColorB.rgb, clamp(fold * 0.28 + 0.2 * sin(r * 5.0 - t), 0.0, 1.0)) * (arc * 1.25 + halo);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * (boundary + exp(-r * 7.5) * 0.65) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
