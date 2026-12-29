/*{
  "DESCRIPTION": "RIBGLASS_001 - Full-bleed architectural fluted glass panel v3 refracting flowing neon light ribbons",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["RIBGLASS", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 10.0, "MAX": 48.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.20, 0.78, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.34, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Vertical fluted glass lens refraction distortion
  float ribX = fract(uv.x * uRibs) - 0.5;
  vec2 refr = vec2(uv.x + sin(ribX * 6.2831853) * 0.045, uv.y);

  // Flowing neon bands behind the ribbed glass
  float w1 = exp(-abs(refr.y - sin(refr.x * 2.8 + t * 1.4) * 0.28) * 9.5);
  float w2 = exp(-abs(refr.y + cos(refr.x * 2.4 - t * 1.1) * 0.26) * 9.5);
  float glassEdge = exp(-abs(abs(ribX) - 0.48) * 30.0) * 0.38;
  float sheen = pow(max(0.0, cos(ribX * 6.2831853)), 8.0) * (w1 + w2) * 0.85;

  vec3 col = uColorA.rgb * (w1 * 1.25 + glassEdge * 0.7);
  col += uColorB.rgb * (w2 * 1.25);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * sheen * (0.75 + 0.6 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
