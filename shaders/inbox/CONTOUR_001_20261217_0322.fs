/*{
  "DESCRIPTION": "CONTOUR_001 - Full-bleed topographic neon elevation contour map v3 with flowing elevation bands",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CONTOUR", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 10.0, "MIN": 5.0, "MAX": 20.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.88, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.76, 0.16, 1.0, 1.0] },
    { "NAME": "uColorPeak", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = uv * 2.4;
  float h = 0.0;
  h += sin(p.x * 1.4 + t * 0.55) * cos(p.y * 1.2 - t * 0.42);
  h += 0.55 * sin(p.x * 2.6 - p.y * 1.9 + t * 0.85);
  h += 0.35 * cos(length(p - vec2(sin(t * 0.35), cos(t * 0.28)) * 0.9) * 2.8 - t * 1.1);
  float elev = clamp(0.5 + 0.32 * h, 0.0, 1.0);

  float band = fract(elev * uLevels - t * 0.32);
  float lineCore = exp(-abs(band - 0.5) * 34.0);
  float lineHalo = exp(-abs(band - 0.5) * 8.2) * 0.40;
  float major = exp(-abs(fract(elev * uLevels * 0.25) - 0.5) * 28.0);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, elev) * (lineCore * 1.28 + lineHalo + 0.14 * elev);
  col += mix(uColorPeak.rgb, vec3(1.0), 0.42) * major * (0.55 + 0.55 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
