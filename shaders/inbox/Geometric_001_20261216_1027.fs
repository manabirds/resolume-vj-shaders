/*{
  "DESCRIPTION": "Geometric_001 - Full-bleed nested rotating sacred polygon matrix v3 with razor-sharp neon bevels (replacement for broken Geometric)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Geometric", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 10.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.92, 0.18, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

float sdPoly(vec2 p, float n) {
  float a = atan(p.y, p.x);
  float r = 6.2831853 / n;
  return cos(floor(0.5 + a / r) * r - a) * length(p);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec3 col = vec3(0.0);
  float beat = 1.0 + 0.14 * uAudioLow;

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float dir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    vec2 p = rot2(t * (0.28 + 0.06 * fi) * dir) * uv;
    float dPoly = sdPoly(p, uSides);
    float target = (0.14 + 0.135 * fi) * beat;
    float edge = abs(dPoly - target);
    float core = exp(-edge * 44.0);
    float halo = exp(-edge * 9.5) * 0.38;
    vec3 pCol = mix(uColorA.rgb, uColorB.rgb, fi / 5.0);
    col += pCol * (core * 1.25 + halo);
  }

  // Full-bleed faint isometric background frame lines
  vec2 g = abs(fract(uv * 5.0 + vec2(t * 0.2, 0.0)) - 0.5);
  col += uColorA.rgb * (exp(-g.x * 36.0) + exp(-g.y * 36.0)) * 0.16;

  float coreGlow = exp(-length(uv) * 7.2) * (0.85 + 0.55 * uAudioHigh);
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * coreGlow;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
