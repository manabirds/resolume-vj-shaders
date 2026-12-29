/*{
  "DESCRIPTION": "PHYLLOTAX_002 - Full-bleed breathing golden-spiral lotus bloom v3 in emerald, amber-gold, and violet (seamless integer arms)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PHYLLOTAX", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.80, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uArms", "TYPE": "float", "DEFAULT": 13.0, "MIN": 8.0, "MAX": 24.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.06, 0.94, 0.62, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.24, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [0.68, 0.20, 1.0, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float n1 = max(floor(uArms + 0.5), 8.0);
  float n2 = max(floor(n1 * 0.618034 + 0.5), 5.0);

  float sw1 = (ang / 6.2831853 + 0.5) * n1 + r * 5.2 - t * 0.95;
  float sw2 = (ang / 6.2831853 + 0.5) * n2 - r * 4.4 + t * 0.72;

  float f1 = abs(fract(sw1) - 0.5);
  float f2 = abs(fract(sw2) - 0.5);
  float petal = exp(-length(vec2(f1, f2 * 0.85)) * 12.5);
  float vein = exp(-min(f1, f2) * 32.0) * 0.48;
  float pulse = 0.42 + 0.58 * sin(r * 9.0 - t * 2.6 + cos(ang * 3.0 + t));

  vec3 col = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(r * 4.0 - t * 0.8)) * (petal * 1.32 + vein) * pulse;
  col += mix(uColorC.rgb, vec3(1.0), 0.4) * exp(-r * 9.5) * (0.75 + 0.45 * uAudioLow);
  col += mix(uColorB.rgb, vec3(1.0), 0.45) * petal * pow(max(0.0, sin(r * 14.0 - t * 4.0)), 6.0) * (0.7 + 0.6 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
