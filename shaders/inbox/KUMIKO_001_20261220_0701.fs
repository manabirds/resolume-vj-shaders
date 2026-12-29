/*{
  "DESCRIPTION": "KUMIKO v3 - Illuminated hexagonal Kumiko wooden lattice screen with warm lantern glow and traveling light",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KUMIKO", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.5, "MIN": 2.0, "MAX": 9.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  vec2 r = vec2(1.0, 1.7320508);
  vec2 h = r * 0.5;
  vec2 a = mod(p, r) - h;
  vec2 b = mod(p - h, r) - h;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 id = p - gv;

  float hexD = max(dot(abs(gv), normalize(r)), abs(gv.x));
  float outerFrame = exp(-abs(hexD - 0.5) * 34.0);
  float d0 = abs(gv.x);
  float d1 = abs(gv.x * 0.5 + gv.y * 0.8660254);
  float d2 = abs(gv.x * 0.5 - gv.y * 0.8660254);
  float spokes = exp(-min(d0, min(d1, d2)) * 42.0);
  float innerHex = exp(-abs(hexD - 0.26) * 38.0);

  float sweep = 0.5 + 0.5 * sin(length(id) * 0.85 - t * 2.1 + id.x * 0.4);
  vec3 gold = vec3(1.0, 0.78, 0.34);
  vec3 lantern = vec3(0.95, 0.38, 0.16);
  vec3 cyan = vec3(0.18, 0.72, 0.88);
  vec3 col = mix(lantern, cyan, 0.5 + 0.5 * sin(id.y * 0.6 + t * 0.4)) * (0.18 + 0.48 * sweep)
           + gold * (outerFrame * 1.25 + spokes * 0.95 + innerHex * 0.85);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
