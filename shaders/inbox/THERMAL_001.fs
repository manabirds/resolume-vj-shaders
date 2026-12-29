/*{
  "DESCRIPTION": "THERMAL_001 - Full-bleed neon thermal contour heatmap v3 with sharp topographic plasma iso-bands",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["THERMAL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uBands", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCold", "TYPE": "color", "DEFAULT": [0.06, 0.45, 1.0, 1.0] },
    { "NAME": "uColorMid", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.62, 1.0] },
    { "NAME": "uColorHot", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.24, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float heat = 0.0;
  heat += sin(uv.x * 3.1 + t * 0.9) * cos(uv.y * 2.8 - t * 0.7);
  heat += 0.65 * sin(length(uv - vec2(sin(t * 0.5) * 0.45, cos(t * 0.4) * 0.32)) * 6.5 - t * 2.2);
  heat += 0.45 * cos(length(uv + vec2(cos(t * 0.6) * 0.42, sin(t * 0.45) * 0.30)) * 5.8 - t * 1.8);
  float normH = clamp(0.5 + 0.36 * heat, 0.0, 1.0);

  // Sharp neon topographic contour lines + glowing thermal wash
  float band = fract(normH * uBands - t * 0.25);
  float isoCore = exp(-abs(band - 0.5) * 28.0);
  float isoHalo = exp(-abs(band - 0.5) * 7.5) * 0.42;

  vec3 ramp = mix(uColorCold.rgb, uColorMid.rgb, smoothstep(0.05, 0.55, normH));
  ramp = mix(ramp, uColorHot.rgb, smoothstep(0.55, 0.95, normH));

  vec3 col = ramp * (0.24 * normH + isoCore * 1.28 + isoHalo);
  col += vec3(1.0, 0.96, 0.85) * pow(normH, 4.0) * (0.35 + 0.55 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
