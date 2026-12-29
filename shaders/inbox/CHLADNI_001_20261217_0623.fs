/*{
  "DESCRIPTION": "CHLADNI_001 - Full-bleed acoustic Chladni nodal standing-wave pattern v3 with smooth morphing harmonics (zero floor stepping)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHLADNI", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.88, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.86, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float n = uModeN + 0.35 * sin(t * 0.42);
  float m = uModeM + 0.35 * cos(t * 0.36);
  vec2 p = uv * 3.1415926;

  float ch1 = cos(n * p.x) * cos(m * p.y) - cos(m * p.x) * cos(n * p.y);
  float ch2 = sin(n * p.x + t * 0.8) * sin(m * p.y - t * 0.6);
  float field = mix(ch1, ch2, 0.25 + 0.15 * sin(t * 0.5));

  float nodalCore = exp(-abs(field) * 14.0);
  float nodalHalo = exp(-abs(field) * 3.8) * 0.42;
  float spark = pow(nodalCore, 2.5) * (0.65 + 0.65 * uAudioHigh);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(length(uv) * 4.5 - t * 1.4)) * (nodalCore * 1.28 + nodalHalo);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * spark;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
