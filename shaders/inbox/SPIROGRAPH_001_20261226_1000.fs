/*{
  "DESCRIPTION": "SPIROGRAPH_001 - Full-bleed glowing neon spirograph hypotrochoid curves v3 with harmonic petal waves (no center gap)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SPIROGRAPH", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 0.92, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.88, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  float r = length(uv);
  float ang = atan(uv.y, uv.x);
  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.16 * uAudioLow;

  // Layered spirograph rose-envelope orbits
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float radBase = (0.16 + 0.115 * fi) * beat;
    float lobe = (0.08 + 0.028 * fi) * sin(ang * (uPetals + mod(fi, 2.0) * 2.0) + t * (1.2 - fi * 0.18) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0));
    float lobe2 = 0.04 * cos(ang * (uPetals * 2.0) - t * 1.9 + fi * 1.1);
    float targetR = radBase + lobe + lobe2;
    float d = abs(r - targetR);
    float core = exp(-d * 48.0);
    float halo = exp(-d * 9.5) * 0.32;
    vec3 ringCol = mix(uColorA.rgb, uColorB.rgb, fi / 5.0);
    col += ringCol * (core * 1.05 + halo);
  }

  float sparkle = pow(max(0.0, sin(ang * uPetals * 2.0 + r * 14.0 - t * 4.0)), 8.0) * exp(-abs(r - 0.45) * 4.0);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * (sparkle * 0.95 + exp(-r * 7.5) * 0.65) * (0.8 + 0.5 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
