/*{
  "DESCRIPTION": "ISOMETRIC v3 - Pulsing isometric neon cube lattice with faceted shading and traveling wave heights",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ISOMETRIC", "Geometric", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.48, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.5, "MIN": 2.5, "MAX": 10.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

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

  float ang = atan(gv.y, gv.x);
  float face = 0.0;
  if (ang > 0.5236 && ang < 2.618) face = 1.0;
  else if (ang >= -1.5708 && ang <= 0.5236) face = 0.62;
  else face = 0.36;

  float hexDist = max(dot(abs(gv), normalize(r)), abs(gv.x));
  float edge = exp(-abs(hexDist - 0.5) * 32.0);
  float inner = exp(-min(abs(gv.x), min(abs(gv.x * 0.5 + gv.y * 0.866025), abs(gv.x * 0.5 - gv.y * 0.866025))) * 34.0)
              * smoothstep(0.02, 0.1, hexDist);

  float wave = 0.5 + 0.5 * sin(length(id) * 0.9 - t * 2.4 + sin(id.x * 0.7) * 0.8);
  vec3 tint = pal(0.5 + length(id) * 0.09 + t * 0.07);
  vec3 col = tint * (face * (0.28 + 0.52 * wave) + edge * 1.15 + inner * 0.68);

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
