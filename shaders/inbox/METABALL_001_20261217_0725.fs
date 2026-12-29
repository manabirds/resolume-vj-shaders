/*{
  "DESCRIPTION": "METABALL_001 - Full-bleed liquid neon metaballs v3 with electric contour rims and iridescent fusion glow",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["METABALL", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.10, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.6, "MAX": 2.4 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.94, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.92, 0.16, 0.88, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.32, 1.0] }
  ]
}*/

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  float field = 0.0;
  vec3 tint = vec3(0.0);
  float beat = 1.0 + 0.22 * uAudioLow;

  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float ang = fi * 0.785398 + t * (0.42 + 0.08 * mod(fi, 3.0));
    vec2 center = vec2(
      sin(ang * 1.15 + fi * 1.7) * (0.62 + 0.18 * sin(t * 0.55 + fi)),
      cos(ang * 0.92 - fi * 1.1) * (0.44 + 0.14 * cos(t * 0.48 + fi))
    );
    float rad = (0.14 + 0.05 * sin(t * 1.3 + fi * 2.1)) * beat;
    float d2 = dot(p - center, p - center) + 0.012;
    float contrib = (rad * rad) / d2;
    field += contrib;
    vec3 orbCol = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(fi * 1.15 + t * 0.65));
    tint += orbCol * contrib;
  }

  vec3 baseCol = tint / max(field, 0.001);
  // Crisp neon membrane contour + soft volumetric glow
  float rim = exp(-abs(field - 1.15) * 10.5);
  float inner = exp(-abs(field - 2.35) * 7.5) * 0.55;
  float halo = exp(-abs(field - 1.15) * 2.8) * 0.42;
  float fill = smoothstep(0.95, 2.1, field) * 0.28;

  // Fine topographic contour bands inside fused liquid
  float rings = exp(-abs(fract(field * 1.6 - t * 0.4) - 0.5) * 22.0) * smoothstep(0.85, 1.4, field) * 0.45;

  vec3 col = baseCol * (rim * 1.45 + inner + halo + fill);
  col += mix(uColorGold.rgb, vec3(1.0), 0.5) * (rings + pow(rim, 2.0) * 0.7) * (0.8 + 0.5 * uAudioHigh);

  // Subtle full-bleed ambient plasma grid sheen behind blobs
  float bgWave = 0.08 * (0.5 + 0.5 * sin(p.x * 5.0 + t * 0.8) * cos(p.y * 5.0 - t * 0.6));
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * bgWave;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
