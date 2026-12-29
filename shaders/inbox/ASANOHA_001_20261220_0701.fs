/*{
  "DESCRIPTION": "ASANOHA v3 - Asanoha hemp-leaf geometric star lattice with pulsing crimson-gold edges and jade highlights",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ASANOHA", "NeoJapan", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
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
  float star = abs(sin(atan(gv.y, gv.x) * 3.0));
  float inner = exp(-abs(hexD - 0.24 - 0.14 * star) * 34.0);
  float rays = exp(-min(abs(gv.x), min(abs(gv.x * 0.5 + gv.y * 0.8660254), abs(gv.x * 0.5 - gv.y * 0.8660254))) * 44.0);
  float border = exp(-abs(hexD - 0.5) * 38.0);

  float wave = 0.5 + 0.5 * sin(length(id) * 0.9 - t * 2.2);
  vec3 crimson = vec3(0.95, 0.2, 0.34);
  vec3 gold = vec3(1.0, 0.82, 0.32);
  vec3 jade = vec3(0.18, 0.78, 0.62);

  vec3 col = mix(crimson, jade, 0.5 + 0.5 * sin(id.x * 0.6 + t * 0.5)) * (inner * 0.9 + 0.2 * wave)
           + gold * (rays * 0.95 + border * 1.15) * (0.65 + 0.55 * wave);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
