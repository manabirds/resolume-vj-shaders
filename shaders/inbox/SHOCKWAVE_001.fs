/*{
  "DESCRIPTION": "SHOCKWAVE_001 - Full-bleed concentric acoustic shockwave ripples v3 with electric distortion rings and golden flash core",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SHOCKWAVE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.96, 0.16, 0.72, 1.0] },
    { "NAME": "uColorFlash", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.34, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  float wobble = 0.03 * sin(ang * 8.0 - t * 4.2) * (0.65 + 0.55 * uAudioLow);

  float phase1 = fract((r + wobble) * uWaves * 0.55 - t * 1.4);
  float phase2 = fract((r - wobble) * uWaves * 0.55 - t * 1.4 + 0.5);

  float ring1 = exp(-abs(phase1 - 0.5) * 28.0);
  float ring2 = exp(-abs(phase2 - 0.5) * 32.0);
  float halo = exp(-abs(phase1 - 0.5) * 7.2) * 0.44;
  float flare = exp(-r * 6.0) * (0.95 + 0.65 * uAudioLow);

  vec3 col = uColorA.rgb * (ring1 * 1.32 + halo);
  col += uColorB.rgb * (ring2 * 1.15);
  col += mix(uColorFlash.rgb, vec3(1.0), 0.5) * (flare + ring1 * pow(0.5 + 0.5 * sin(ang * 12.0 + t * 5.0), 4.0) * 0.7) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
