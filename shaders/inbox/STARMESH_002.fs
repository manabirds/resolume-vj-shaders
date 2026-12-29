/*{
  "DESCRIPTION": "STARMESH_002 - Full-bleed isometric solar-prism constellation lattice v3 with drifting vertices and traveling triangular energy waves",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["STARMESH", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.5, "MAX": 12.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [1.0, 0.72, 0.22, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.56, 1.0] },
    { "NAME": "uColorC", "TYPE": "color", "DEFAULT": [0.18, 0.62, 1.0, 1.0] }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a), s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  vec2 p = rot2(t * 0.14) * (uv * uScale);
  // Subtle undulating mesh warp
  p += vec2(sin(p.y * 0.7 + t * 0.9), cos(p.x * 0.7 - t * 0.8)) * 0.28;

  // Triangulated 3-axis isometric laser web
  vec2 n1 = vec2(1.0, 0.0);
  vec2 n2 = vec2(0.5, 0.8660254);
  vec2 n3 = vec2(-0.5, 0.8660254);

  float g1 = abs(fract(dot(p, n1) - t * 0.18) - 0.5);
  float g2 = abs(fract(dot(p, n2) + t * 0.14) - 0.5);
  float g3 = abs(fract(dot(p, n3) - t * 0.12) - 0.5);

  float dEdge = min(g1, min(g2, g3));
  float lineCore = exp(-dEdge * 38.0);
  float lineHalo = exp(-dEdge * 9.5) * 0.42;

  // Glowing star nodes at triple intersections
  float dNode = length(vec2(g1, g2));
  float starNode = exp(-dNode * 16.0) * (0.85 + 0.75 * pow(0.5 + 0.5 * sin(dot(p, n3) * 3.14 - t * 3.6), 4.0));

  // Sweeping energy wave lighting up the prism mesh
  float wave = 0.42 + 0.58 * sin(length(uv) * 7.0 - t * 2.4 + atan(uv.y, uv.x));
  float cMix = 0.5 + 0.5 * sin(p.x * 0.45 + p.y * 0.35 - t * 0.9);
  vec3 meshCol = mix(uColorA.rgb, uColorB.rgb, cMix);

  vec3 col = meshCol * (lineCore * 1.15 + lineHalo) * wave;
  col += mix(uColorC.rgb, vec3(1.0), 0.45) * starNode * (1.2 + 0.5 * uAudioHigh);
  col += mix(uColorA.rgb, uColorC.rgb, 0.5) * exp(-dNode * 5.0) * 0.18;

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
