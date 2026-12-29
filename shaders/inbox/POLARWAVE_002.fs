/*{
  "DESCRIPTION": "POLARWAVE_002 - Full-bleed tilted 3D harmonic wave topography v3 with layered neon contour ridges and sweeping amber/cyan laser arcs",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POLARWAVE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 26.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.44, 0.14, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [0.70, 0.18, 1.0, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Perspective-tilted polar ellipse giving dramatic 3D arena amphitheater feel
  vec2 p = vec2(uv.x * 0.92, (uv.y + 0.08) * 1.48);
  float r = length(p);
  float ang = atan(p.y, p.x);

  // Stacked harmonic ribbon waves sweeping outward in perspective
  float ripple = 0.09 * sin(ang * 5.0 - t * 1.6 + r * 6.0) * (0.65 + 0.55 * uAudioLow)
               + 0.05 * cos(ang * 10.0 + t * 2.2 - r * 9.0);
  float zVal = (r + ripple) * uLayers - t * 1.85;
  float ridgeIdx = floor(zVal);
  float dRidge = abs(fract(zVal) - 0.5);

  float core = exp(-dRidge * 38.0);
  float halo = exp(-dRidge * 9.0) * 0.44;

  // Traveling angular laser strobe pulses around alternating rings
  float pulsePhase = mod(ridgeIdx, 2.0) < 0.5 ? (ang - t * 1.8) : (-ang - t * 1.5);
  float arcPulse = 0.35 + 0.95 * pow(0.5 + 0.5 * sin(pulsePhase * 2.0 + ridgeIdx * 0.9), 4.0) * (0.7 + 0.6 * uAudioHigh);

  // Subtle vertical horizon glow beams at the flanks
  float flankWave = exp(-abs(fract(uv.x * 6.0 + sin(uv.y * 4.0 - t * 1.2) * 0.25) - 0.5) * 42.0) * 0.22;

  float cMix = 0.5 + 0.5 * sin(ridgeIdx * 0.55 - t * 0.95);
  vec3 c1 = mix(uColorA.rgb, uColorB.rgb, cMix);
  vec3 c2 = mix(c1, uColorC.rgb, 0.5 + 0.5 * sin(ang * 2.0 + r * 3.0 - t));

  vec3 col = c2 * (core * 1.24 + halo) * arcPulse;
  col += mix(uColorA.rgb, uColorC.rgb, 0.5) * flankWave;
  col += mix(uColorB.rgb, vec3(1.0), 0.45) * exp(-r * 8.5) * (0.55 + 0.45 * uAudioLow);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
