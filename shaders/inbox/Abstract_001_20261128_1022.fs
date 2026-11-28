/*{
  "DESCRIPTION": "Organic bioluminescent ferrofluid and Voronoi water caustics loop",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Organic"],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "fluidScale",
      "TYPE": "float",
      "DEFAULT": 2.6,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "warpDepth",
      "TYPE": "float",
      "DEFAULT": 1.15,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "causticSharp",
      "TYPE": "float",
      "DEFAULT": 1.8,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    }
  ]
}*/

#ifdef GL_ES
precision highp float;
#endif

vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

float hash21(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 rot = mat2(0.80, -0.60, 0.60, 0.80);
  for (int i = 0; i < 4; i++) {
    v += a * vnoise(p);
    p = rot * p * 2.02 + vec2(1.7, 9.2);
    a *= 0.5;
  }
  return v;
}

vec2 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float d1 = 8.0;
  float d2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.42 * sin(t + 6.28318 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < d1) {
        d2 = d1;
        d1 = d;
      } else if (d < d2) {
        d2 = d;
      }
    }
  }
  float s1 = sqrt(d1);
  float s2 = sqrt(d2);
  return vec2(s1, s2 - s1);
}

vec3 palette(float t, float shift) {
  vec3 a = vec3(0.18, 0.38, 0.52);
  vec3 b = vec3(0.28, 0.42, 0.46);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.55, 0.15, 0.35) + shift;
  return a + b * cos(6.28318 * (c * t + d));
}

float ferroHeight(vec2 p, float t) {
  vec2 q = vec2(fbm(p + t * 0.12), fbm(p + vec2(5.2, 1.3) - t * 0.1));
  vec2 wp = p + warpDepth * (q - 0.5);
  vec2 v1 = voronoi(wp, t * 0.85);
  vec2 v2 = voronoi(wp * 1.85 + vec2(3.1, 2.4), -t * 0.65);
  return mix(v1.x, v2.x, 0.38) - 0.28 * v1.y;
}

void main() {
  vec2 res = RENDERSIZE.xy;
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * speed;
  float breath = 1.0 + pulse * 0.16 * sin(t * 1.4);

  vec2 p = uv * fluidScale * breath;
  float flow = fbm(p * 0.7 + vec2(t * 0.08, -t * 0.06));
  vec2 wp = p + warpDepth * 0.85 * vec2(cos(flow * 6.28318), sin(flow * 6.28318));

  vec2 vMain = voronoi(wp, t * 0.9);
  vec2 vSub = voronoi(wp * 2.1 + 1.7, -t * 0.7);

  float eps = 0.03;
  float h0 = ferroHeight(p, t);
  float hx = ferroHeight(p + vec2(eps, 0.0), t);
  float hy = ferroHeight(p + vec2(0.0, eps), t);
  vec3 norm = normalize(vec3(h0 - hx, h0 - hy, eps * 1.6));
  vec3 lightDir = normalize(vec3(0.45 * sin(t * 0.3), 0.55 * cos(t * 0.25), 0.8));
  float diff = max(dot(norm, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 18.0);

  float edge1 = 1.0 - smoothstep(0.0, 0.38, vMain.y);
  float edge2 = 1.0 - smoothstep(0.0, 0.45, vSub.y);
  float caustic = pow(max(edge1 * 0.72 + edge2 * 0.48, 0.0001), causticSharp);
  caustic *= (1.0 + pulse * 0.45 * (0.5 + 0.5 * sin(t * 1.8 - vMain.x * 4.0)));

  vec3 deepCol = palette(flow * 0.8 + h0 * 0.35, hueShift) * 0.28;
  vec3 causticCol = palette(vMain.x * 0.65 + flow * 0.4 + 0.22, hueShift);
  vec3 ferroCol = mix(vec3(0.02, 0.04, 0.07), deepCol, 0.6 + 0.4 * diff);

  float dustField = pow(max(vnoise(uv * 16.0 + vec2(t * 0.25, -t * 0.18)), 0.0001), 7.5);
  vec3 col = ferroCol;
  col += causticCol * caustic * glowIntensity;
  col += mix(vec3(0.4, 0.8, 1.0), causticCol, 0.5) * spec * (0.55 + 0.45 * glowIntensity);
  col += causticCol * dustField * 1.4 * glowIntensity;

  float vig = smoothstep(1.35, 0.22, length(uv));
  col *= 0.35 + 0.65 * vig;
  col = col / (1.0 + 0.55 * col);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}