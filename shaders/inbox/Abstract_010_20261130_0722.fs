/*{
  "DESCRIPTION": "Organic bioluminescent ferrofluid and Voronoi caustics background for Layer 2",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Organic"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "scale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 5.5},
    {"NAME": "fluidity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.5},
    {"NAME": "causticSharp", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.5, "MAX": 4.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "centerCalm", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0}
  ]
}*/

vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash22(i).x;
  float b = hash22(i + vec2(1.0, 0.0)).x;
  float c = hash22(i + vec2(0.0, 1.0)).x;
  float d = hash22(i + vec2(1.0, 1.0)).x;
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p, float t) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.8, -0.6, 0.6, 0.8);
  for (int i = 0; i < 4; i++) {
    v += a * vnoise(p + vec2(t * 0.18, -t * 0.14));
    p = rot * p * 2.03;
    a *= 0.5;
  }
  return v;
}

vec2 voronoiCaustic(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float md1 = 8.0;
  float md2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.42 * sin(t * 0.85 + 6.2831 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md1) {
        md2 = md1;
        md1 = d;
      } else if (d < md2) {
        md2 = d;
      }
    }
  }
  return vec2(sqrt(md1), sqrt(md2) - sqrt(md1));
}

vec3 bioPalette(float t, float shift) {
  vec3 a = vec3(0.08, 0.14, 0.24);
  vec3 b = vec3(0.22, 0.42, 0.52);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.52, 0.36, 0.18) + vec3(shift);
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  float r = length(uv);

  vec2 warp = vec2(
    fbm(uv * scale * 0.75 + vec2(0.0, t * 0.2), t),
    fbm(uv * scale * 0.75 + vec2(5.2, -t * 0.16), t)
  );
  vec2 p = uv * scale + (warp - 0.5) * fluidity * 2.2;

  vec2 v1 = voronoiCaustic(p, t);
  vec2 v2 = voronoiCaustic(p * 1.65 - warp * 0.8, -t * 0.7);

  float ridge = pow(clamp(1.0 - v1.y * 1.4, 0.0, 1.0), causticSharp);
  float subGlow = smoothstep(0.9, 0.05, v2.x) * 0.55;
  float aurora = 0.5 + 0.5 * sin(p.x * 0.9 + warp.y * 4.0 + t * 0.6);

  float calm = mix(1.0, smoothstep(0.05, 0.82, r), centerCalm * 0.78);
  float energy = (ridge * 0.85 + subGlow * 0.5 + aurora * 0.25) * calm;
  energy *= (1.0 + pulse * 0.45 * (0.5 + 0.5 * sin(t * 1.8)));

  vec3 baseCol = bioPalette(warp.x * 0.65 + v1.x * 0.35 + aurora * 0.2, hueShift);
  vec3 highlight = bioPalette(ridge * 0.5 + 0.35, hueShift + 0.12);
  vec3 col = mix(baseCol * 0.45, highlight * 1.35, clamp(energy, 0.0, 1.0));
  col += vec3(0.04, 0.12, 0.18) * ridge * pulse * calm;
  col *= smoothstep(1.45, 0.25, r) * 0.85 + 0.15;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
