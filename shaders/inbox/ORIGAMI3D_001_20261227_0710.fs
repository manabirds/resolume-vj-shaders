/*{
  "DESCRIPTION": "ORIGAMI3D v3 - Faceted geometric origami fold planes with dynamic directional light and crisp crease glow",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ORIGAMI3D", "Geometric", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.34, 0.66)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec2 p = uv * uScale;

  vec2 id = floor(p);
  vec2 f = fract(p) - 0.5;
  float flip = mod(id.x + id.y, 2.0) < 0.5 ? 1.0 : -1.0;
  float diag = f.x * flip - f.y;
  float tri = diag > 0.0 ? 1.0 : 0.0;

  float crease = min(abs(diag) * 0.7071, min(abs(abs(f.x) - 0.5), abs(abs(f.y) - 0.5)));
  float phase = sin(id.x * 0.9 + id.y * 0.7 + t * 1.4 + tri * 1.5708);
  vec3 n = normalize(vec3(flip * (tri * 2.0 - 1.0) * (0.45 + 0.3 * phase), phase * 0.55, 0.85));
  vec3 lDir = normalize(vec3(sin(t * 0.6), cos(t * 0.5), 0.75));
  float diff = max(0.0, dot(n, lDir));
  float spec = pow(max(0.0, dot(reflect(-lDir, n), vec3(0.0, 0.0, 1.0))), 16.0);

  vec3 base = pal(0.5 + (id.x * 0.11 + id.y * 0.17) + tri * 0.18 + t * 0.05);
  float edge = exp(-crease * 36.0);
  vec3 col = base * (0.2 + 0.78 * diff) + vec3(1.0, 0.97, 0.92) * spec * 0.65 + pal(0.08 + t * 0.08) * edge * 1.15;

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
