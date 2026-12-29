/*{
  "DESCRIPTION": "MANDELBOX v3 - Raymarched folding Mandelbox fractal chamber with orbit-trap neon illumination",
  "CREDIT": "Kiwami VJ-Deck v3",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MANDELBOX", "Fractal", "v3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": -2.15, "MIN": -3.0, "MAX": -1.6 },
    { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uHueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 pal(float t) {
  return 0.5 + 0.5 * cos(6.28318 * (t + uHueShift + vec3(0.0, 0.33, 0.67)));
}

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

vec2 mapBox(vec3 p, float t) {
  p.xz = rot(t * 0.28) * p.xz;
  p.yz = rot(t * 0.21) * p.yz;
  vec3 c = p;
  float dr = 1.0;
  float trap = 10.0;
  float s = uScale + 0.12 * sin(t * 0.45);

  for (int i = 0; i < 7; i++) {
    p = clamp(p, -1.0, 1.0) * 2.0 - p;
    float r2 = dot(p, p);
    if (r2 < 0.25) {
      p *= 4.0;
      dr *= 4.0;
    } else if (r2 < 1.0) {
      float inv = 1.0 / max(0.001, r2);
      p *= inv;
      dr *= inv;
    }
    p = p * s + c;
    dr = dr * abs(s) + 1.0;
    trap = min(trap, length(p.xy));
  }
  return vec2(length(p) / max(1.0, abs(dr)), trap);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * uSpeed;
  vec3 ro = vec3(0.0, 0.0, 3.8 + 0.6 * sin(t * 0.4));
  vec3 rd = normalize(vec3(uv, -1.45));

  float dist = 0.0;
  vec3 col = vec3(0.0);

  for (int i = 0; i < 42; i++) {
    vec3 p = ro + rd * dist;
    vec2 m = mapBox(p, t);
    float d = m.x;
    col += pal(m.y * 0.55 + dist * 0.12 + t * 0.08) * exp(-abs(d) * 26.0) * 0.055;
    if (d < 0.003 || dist > 8.0) break;
    dist += max(0.015, d * 0.85);
  }

  col = 1.0 - exp(-col * uIntensity * 1.28);
  float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
