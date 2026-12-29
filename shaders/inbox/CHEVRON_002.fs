/*{
  "DESCRIPTION": "CHEVRON_002 - Full-bleed horizontal twin-wing arrow chevrons v3 framing center stage in solar gold, magenta, and cyan",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CHEVRON", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 8.5, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.24, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.18, 0.62, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [0.06, 0.92, 1.0, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Horizontal outward-pointing wing chevrons framing center logo
  float coord = (abs(uv.x) + abs(uv.y) * 0.95) * uDensity - t * 2.4;
  float idx = floor(coord);
  float d = abs(fract(coord) - 0.5);
  float core = exp(-d * 34.0);
  float halo = exp(-d * 8.5) * 0.46;

  float chase = 0.36 + 0.64 * pow(0.5 + 0.5 * sin(idx * 0.9 - t * 4.2), 3.5);
  float horizon = exp(-abs(uv.y) * 58.0) * (0.45 + 0.55 * sin(abs(uv.x) * 14.0 - t * 5.0));

  vec3 col1 = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(idx * 0.45 - t));
  vec3 col = col1 * (core * 1.24 + halo) * chase;
  col += mix(uColorC.rgb, vec3(1.0), 0.42) * horizon * (0.85 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
