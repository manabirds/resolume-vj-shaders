/*{
  "DESCRIPTION": "WAVEGRID_001 - Full-bleed 3D synthwave undulating grid landscape v3 with neon horizon waves",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["WAVEGRID", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.16, 0.72, 1.0] },
    { "NAME": "uColorSun", "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.28, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dual mirrored horizon perspective planes (top ceiling + bottom synthwave floor)
  float yAbs = max(abs(uv.y), 0.025);
  float z = 0.55 / yAbs;
  float x = uv.x / yAbs;
  float ripple = 0.18 * sin(x * 1.4 + t * 1.8) * cos(z * 0.9 - t * 2.2) * (0.65 + 0.55 * uAudioLow);

  vec2 gridUV = vec2(x * 0.85, z + t * 2.4 + ripple);
  vec2 f = abs(fract(gridUV * (uScale * 0.35)) - 0.5);

  float line = exp(-f.x * 28.0) + exp(-f.y * 28.0);
  float halo = (exp(-f.x * 7.5) + exp(-f.y * 7.5)) * 0.32;
  float farMask = smoothstep(0.03, 0.16, yAbs);
  float horizon = exp(-abs(uv.y) * 9.0) * (0.95 + 0.55 * uAudioLow);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, smoothstep(0.0, 0.5, abs(uv.y))) * (line + halo) * farMask;
  col += mix(uColorSun.rgb, vec3(1.0), 0.45) * horizon * (0.8 + 0.45 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
