/*{
  "DESCRIPTION": "SEIGAIHA v3 - Luminous Seigaiha traditional wave arcs in deep indigo, cyan sheen, and shimmering gold rims",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEIGAIHA", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;
  p.y += t * 0.22;

  float row = floor(p.y * 2.0);
  vec2 q = vec2(fract(p.x + mod(row, 2.0) * 0.5) - 0.5, fract(p.y * 2.0) * 0.5);
  float r = length(q);
  float waveRing = exp(-abs(sin(r * 25.13274 - t * 1.4)) * 9.0);
  float outerRim = exp(-abs(r - 0.5) * 32.0);

  float shimmer = 0.65 + 0.35 * sin(p.x * 3.0 - p.y * 2.0 + t * 1.6);
  vec3 indigo = vec3(0.08, 0.26, 0.68);
  vec3 cyan = vec3(0.22, 0.85, 0.96);
  vec3 gold = vec3(1.0, 0.8, 0.32);

  vec3 col = mix(indigo, cyan, smoothstep(0.0, 0.55, r)) * (0.28 + 0.85 * waveRing) * shimmer
           + gold * outerRim * 1.15;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
