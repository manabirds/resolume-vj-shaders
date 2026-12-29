/*{
  "DESCRIPTION": "POLARWAVE_001_20261224_1700 - Full-bleed concentric harmonic polar wave radar v3 with counter-rotating phase ridges and sweeping strobe pulses",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POLARWAVE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRings", "TYPE": "float", "DEFAULT": 11.0, "MIN": 5.0, "MAX": 20.0 },
    { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.16, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float lobeCount = max(floor(uLobes + 0.5), 3.0);

  // Layer 1: Primary outward-propagating harmonic polar wave contours (full-bleed)
  float warp1 = 0.085 * (0.65 + 0.55 * uAudioLow) * sin(ang * lobeCount + t * 1.4 + r * 4.5);
  float warp2 = 0.045 * cos(ang * (lobeCount * 2.0 - 2.0) - t * 2.1 - r * 7.2);
  float wavePhase = (r + warp1 + warp2) * uRings - t * 1.65;
  float ridgeDist = abs(fract(wavePhase) - 0.5);

  float core1 = exp(-ridgeDist * 38.0);
  float halo1 = exp(-ridgeDist * 9.5) * 0.42;

  // Layer 2: Counter-rotating crisp harmonic interference rings
  float counterWarp = 0.06 * sin(ang * (lobeCount + 2.0) - t * 1.8 - r * 5.0);
  float wavePhase2 = (r + counterWarp) * (uRings * 0.65) + t * 0.95;
  float ridgeDist2 = abs(fract(wavePhase2) - 0.5);
  float core2 = exp(-ridgeDist2 * 44.0) * 0.78;
  float halo2 = exp(-ridgeDist2 * 11.0) * 0.28;

  // Rotating sweeping laser scan pulse along polar angle
  float sweepAngle = mod(ang - t * 1.15 + 6.2831853, 6.2831853);
  float sweepArc = exp(-min(sweepAngle, 6.2831853 - sweepAngle) * 5.5);
  float sweepOpp = exp(-abs(sweepAngle - 3.1415926) * 5.5);
  float sweepBoost = 0.45 + 0.95 * (sweepArc + sweepOpp) * (0.75 + 0.55 * uAudioHigh);

  // Traveling nodal sparkles along intersecting ridges
  float sparkleMask = pow(max(0.0, sin(ang * lobeCount * 2.0 - t * 2.6 + r * 9.0)), 8.0);
  float nodeGlow = sparkleMask * exp(-ridgeDist * 18.0) * (0.7 + 0.8 * uAudioHigh);

  // Crisp subtle center star core (no empty black hole)
  float centerFlare = exp(-r * 11.0) * (0.65 + 0.45 * uAudioLow);

  // Color blending smoothly across radius and angle
  float hueMix = 0.5 + 0.5 * sin(r * 3.8 - t * 0.85 + ang * 2.0);
  vec3 primaryCol = mix(uColorA.rgb, uColorB.rgb, hueMix);
  vec3 col = vec3(0.0);

  col += primaryCol * (core1 * 1.15 + halo1) * sweepBoost;
  col += mix(uColorB.rgb, uColorA.rgb, 0.35 + 0.65 * cos(r * 5.0 + t)) * (core2 + halo2);
  col += mix(uColorC.rgb, vec3(1.0), 0.45) * nodeGlow * 1.25;
  col += mix(uColorA.rgb, vec3(1.0), 0.55) * centerFlare;

  // Subtle ambient energy wash so 16:9 edges stay rich and luminous
  float ambientField = (0.08 + 0.08 * sin(r * 6.0 - t * 1.2)) * (0.5 + 0.5 * sin(ang * lobeCount + t * 0.8));
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * max(ambientField, 0.0);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
