/*{
  "DESCRIPTION": "CHEVRON_001 - Full-bleed kinetic festival chevron stage arrows v3 with counter-scrolling laser chevrons and sweeping strobe pulses",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHEVRON", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 18.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float ax = abs(uv.x);
  // Layer 1: High-energy outward/upward scrolling main chevrons
  float coord1 = (uv.y + ax * uAngle) * uDensity - t * 2.2;
  float idx1 = floor(coord1);
  float d1 = abs(fract(coord1) - 0.5);
  float core1 = exp(-d1 * 34.0);
  float halo1 = exp(-d1 * 8.5) * 0.46;

  // DMX chase pulse cascading down each chevron rib
  float chase1 = 0.40 + 0.60 * pow(0.5 + 0.5 * sin(idx1 * 0.95 - t * 3.8 + ax * 4.0), 3.0);
  float spark1 = pow(max(0.0, sin(ax * 16.0 - t * 5.2 + idx1 * 1.3)), 8.0) * exp(-d1 * 16.0);

  // Layer 2: Mirrored lower-density background chevrons drifting slower
  float coord2 = (uv.y - ax * (uAngle * 0.72)) * (uDensity * 0.62) + t * 1.15;
  float d2 = abs(fract(coord2) - 0.5);
  float core2 = exp(-d2 * 40.0) * 0.65;
  float halo2 = exp(-d2 * 10.0) * 0.24;

  // Traveling horizontal strobe scan band across the chevron field
  float scanY = sin(t * 1.35) * 0.48;
  float scanBoost = 1.0 + 0.85 * exp(-abs(uv.y - scanY) * 9.0) * (0.65 + 0.55 * uAudioHigh);

  // Crisp center spine laser pulse
  float spine = exp(-ax * 58.0) * (0.45 + 0.55 * sin(uv.y * 12.0 - t * 4.5));

  float mixPhase = 0.5 + 0.5 * sin(coord1 * 0.35 - t * 0.9 + uv.y * 2.0);
  vec3 col1 = mix(uColorA.rgb, uColorB.rgb, mixPhase);
  vec3 col = col1 * (core1 * 1.20 + halo1) * chase1 * scanBoost;
  col += mix(uColorB.rgb, uColorA.rgb, 0.3 + 0.7 * cos(uv.y * 3.0 + t)) * (core2 + halo2);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * (spark1 * 1.15 + spine * 0.75) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
