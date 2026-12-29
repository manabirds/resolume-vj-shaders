/*{
  "DESCRIPTION": "CAUSTICS_001 - Full-bleed shimmering underwater caustic light web v3 with turquoise refraction and sunlit ripples",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CAUSTICS", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.16, 0.56, 1.0, 1.0] },
    { "NAME": "uColorSun", "TYPE": "color", "DEFAULT": [1.0, 0.94, 0.58, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed * 0.65;

  vec2 p = mod(uv * uScale, 6.2831853) - 250.0;
  vec2 i = p;
  float c = 1.0;
  float inten = 0.005;

  for (int n = 0; n < 4; n++) {
    float nt = t * (1.0 - (3.5 / float(n + 1)));
    i = p + vec2(cos(nt - i.x) + sin(nt + i.y), sin(nt - i.y) + cos(nt + i.x));
    c += 1.0 / max(length(vec2(p.x / (sin(i.x + nt) / inten), p.y / (cos(i.y + nt) / inten))), 0.001);
  }
  c /= 4.0;
  c = 1.17 - pow(max(c, 0.0), 1.4);
  float caustic = pow(clamp(abs(c), 0.0, 1.0), 7.5);

  vec3 col = mix(uColorB.rgb, uColorA.rgb, clamp(caustic * 1.6, 0.0, 1.0)) * (0.14 + caustic * 1.85);
  col += uColorSun.rgb * pow(caustic, 2.2) * (0.85 + 0.6 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
