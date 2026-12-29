/*{
  "DESCRIPTION": "PLASMABALL_001 - Full-bleed electric plasma sphere v3 with dancing lightning tendrils and ionized neon halo",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["PLASMABALL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uArcs", "TYPE": "float", "DEFAULT": 9.0, "MIN": 4.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.12, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.92, 0.16, 1.0, 1.0] },
    { "NAME": "uColorCore", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.42, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);

  // Electric tendrils arcing from center core out across full 16:9 frame
  for (int i = 0; i < 9; i++) {
    float fi = float(i);
    float baseAng = fi * (6.2831853 / 9.0) + t * (0.45 + 0.08 * mod(fi, 3.0));
    float jitter = 0.22 * sin(r * 14.0 - t * 6.5 + fi * 2.1)
                 + 0.11 * cos(r * 28.0 + t * 9.2 - fi * 1.4);
    float da = abs(mod(ang - baseAng - jitter + 3.1415926, 6.2831853) - 3.1415926);
    float d = da * max(r, 0.08);
    float bolt = exp(-d * 48.0);
    float glow = exp(-d * 10.5) * 0.36;
    vec3 arcCol = mix(uColorA.rgb, uColorB.rgb, fi / 8.0);
    col += arcCol * (bolt * 1.35 + glow);
  }

  float sphereRim = exp(-abs(r - 0.46) * 26.0) * 0.72;
  float core = exp(-r * 8.0) * (1.05 + 0.65 * uAudioLow);
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * sphereRim;
  col += mix(uColorCore.rgb, vec3(1.0), 0.55) * core * (0.85 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
