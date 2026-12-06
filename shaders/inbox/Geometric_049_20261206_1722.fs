/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "ringScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(hueShift, hueShift + 0.33, hueShift + 0.67);
  return a + b * cos(6.28318 * (c * t + d));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float sdPoly(vec2 p, float r, float n) {
  float an = 3.14159265 / n;
  float he = r * tan(an);
  p = rot(an) * p;
  float bn = mod(atan(p.x, p.y) + an, 2.0 * an) - an;
  vec2 cs = vec2(cos(bn), abs(sin(bn))) * length(p);
  return cs.x - r;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;

  float r = length(uv);
  float angle = atan(uv.y, uv.x);

  // Kaleidoscope fold
  float seg = 6.283185 / floor(symmetry);
  angle = mod(angle + seg * 0.5, seg) - seg * 0.5;
  vec2 p = vec2(cos(angle), sin(angle)) * r;

  vec3 col = vec3(0.0);
  int iters = int(floor(complexity));

  for (int i = 0; i < 7; ++i) {
    if (i >= iters) break;
    float fi = float(i);
    float rad = (0.2 + fi * 0.16) * ringScale;
    float rotSpeed = t * (0.2 + fi * 0.08) * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0);
    
    vec2 q = rot(rotSpeed + r * twist) * p;
    
    // Geometric outlines: concentric polygon and circle rings
    float dPoly = abs(sdPoly(q, rad, 3.0 + mod(fi + symmetry, 4.0)));
    float dCircle = abs(r - rad);
    float d = min(dPoly, dCircle);

    // Inner detail stars
    vec2 qStar = rot(-rotSpeed * 1.5) * p;
    float dStar = abs(sdPoly(qStar, rad * 0.55, 6.0));
    d = min(d, dStar);

    // Dynamic rhythmic pulse
    float pBeat = 1.0 + pulse * 0.25 * sin(t * 3.0 - fi * 0.8);
    float beam = (0.0028 * pBeat) / (d + 0.0035);
    beam = smoothstep(0.0, 1.8, beam);

    vec3 cCol = palette(fi * 0.15 + t * 0.1 + r * 0.3);
    col += cCol * beam * glowIntensity;
  }

  // Central sacred core
  float core = 0.005 / (r + 0.015);
  col += palette(t * 0.2) * core * (0.8 + 0.3 * sin(t * 4.0));

  // Smooth edge vignette to keep frame clean
  col *= smoothstep(1.3, 0.4, r);

  // Soft highlight compression & anti-whiteout
  col = col / (1.0 + col * 0.6);

  // Layer 3 Add/Screen alpha mask
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}