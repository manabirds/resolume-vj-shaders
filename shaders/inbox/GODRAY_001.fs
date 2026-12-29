/*{
  "DESCRIPTION": "GODRAY_001 - Full-bleed volumetric festival godray beams v3 radiating from a glowing dynamic zenith",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GODRAY", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uRays", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.05, 0.94, 1.0, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [0.96, 0.22, 0.78, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 src = vec2(sin(t * 0.38) * 0.26, 0.12 + cos(t * 0.27) * 0.08);
  vec2 p = uv - src;
  float r = length(p);
  float ang = atan(p.y, p.x);

  float shaft1 = pow(0.5 + 0.5 * sin(ang * uRays + t * 0.9), 4.0);
  float shaft2 = pow(0.5 + 0.5 * cos(ang * (uRays * 0.5) - t * 0.65), 6.0);
  float dust = 0.72 + 0.28 * sin(r * 16.0 - t * 3.8 + ang * 3.0);

  float fade = exp(-r * 1.15);
  float sun = exp(-r * 5.2) * (1.05 + 0.65 * uAudioLow);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(ang * 2.0 + t * 0.5)) * shaft1 * dust * fade * 1.25;
  col += uColorC.rgb * shaft2 * fade * (0.65 + 0.55 * uAudioHigh);
  col += mix(uColorA.rgb, vec3(1.0), 0.55) * sun;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
