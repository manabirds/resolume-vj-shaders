/*{
  "DESCRIPTION": "POINCARE_004 - Transparent hyperbolic geodesic arc lattice v3 (hero) for Layer 3 overlay",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["POINCARE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 1.2, "MAX": 4.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.42, "MIN": 0.3, "MAX": 2.4 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.08, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.28, 0.88, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.40, 1.0] }
  ]
}*/


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  vec2 p = uv * uScale;
  float r = length(p);
  float a = atan(p.y, p.x);


  vec3 col = vec3(0.0);
  // 8 orthogonal geodesic arc families
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float ang = fi * 0.785398 + t * 0.22;
    vec2 c = vec2(cos(ang), sin(ang)) * (1.28 + 0.14 * sin(t * 0.8 + fi));
    float arcR = 0.85 + 0.08 * sin(t * 1.1 + fi * 1.5) * (0.6 + uAudioLow);
    float d = abs(length(p - c) - arcR);
    float wire = exp(-d * 34.0);
    float halo = exp(-d * 8.5) * 0.30;
    vec3 tint = mix(uColorA.rgb, uColorB.rgb, fi / 7.0);
    col += tint * (wire * 1.25 + halo);
  }


  // Fine shimmering radial node pulses along geodesic intersections
  float node = exp(-abs(sin(a * 8.0 - t * 0.9)) * 22.0) * exp(-abs(r - 0.85) * 14.0);
  col += mix(uColorGold.rgb, vec3(1.0), 0.35) * node * (0.9 + 0.7 * uAudioHigh);


  col *= uGlow;
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.04, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}