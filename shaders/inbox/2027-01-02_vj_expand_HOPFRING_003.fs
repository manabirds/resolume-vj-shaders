/*{
  "DESCRIPTION": "HOPFRING_003 - Full-bleed Hopf fibration torus ring projection v3 (hero) with linked glowing fiber streams and edge-to-edge energy",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HOPFRING", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 1.2, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.36, "MIN": 0.3, "MAX": 2.3 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 0.92, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.98, 0.22, 0.72, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.30, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  vec3 col = vec3(0.0);
  float beat = 0.88 + 0.32 * uAudioLow;


  // 8 linked Hopf-like fiber circles spanning the full 16:9 viewport
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float theta = fi * 0.785398 + t * 0.35;
    float phi = t * 0.48 + fi * 1.15;
    vec2 center = vec2(cos(theta), sin(theta)) * (0.48 + 0.22 * sin(phi));
    float rad = 0.62 + 0.28 * cos(phi * 0.85) + 0.08 * uAudioLow;


    vec2 q = p - center;
    float dRing = abs(length(q) - rad);
    float ang = atan(q.y, q.x);
    float pulse = 0.65 + 0.35 * sin(ang * 4.0 - t * 2.2 + fi * 1.7);


    float wire = exp(-dRing * 20.0) * pulse;
    float halo = exp(-dRing * 5.0) * 0.36;


    vec3 tint = mix(uColorA.rgb, uColorB.rgb, 0.5 + 0.5 * sin(fi * 0.9 + t * 0.6));
    col += tint * (wire * 0.92 + halo) * 0.55;
  }


  // Secondary harmonic lattice sheen reacting to high frequencies
  float lattice = exp(-abs(sin(p.x * 2.4 + p.y * 1.6 - t * 0.9)) * 18.0) * 0.22;
  col += mix(uColorGold.rgb, vec3(1.0), 0.38) * lattice * (0.75 + 0.65 * uAudioHigh);


  // Keep 16:9 corners bright with subtle ambient lift
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * 0.11;
  col *= uGlow * beat;


  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}
