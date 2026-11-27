/*{
  "DESCRIPTION": "Organic bioluminescent ferrofluid with Voronoi caustics and liquid specular depth",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "scale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.5, "MAX": 6.0},
    {"NAME": "warp", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "glow", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.1, "MAX": 2.5},
    {"NAME": "contrast", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.5}
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 hash2(vec2 p) {
  p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
  return fract(sin(p) * 43758.5453123);
}

vec2 voronoi(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float md = 8.0;
  float sd = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = 0.5 + 0.42 * sin(t + 6.28318 * hash2(n + g));
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        sd = md;
        md = d;
      } else if (d < sd) {
        sd = d;
      }
    }
  }
  return vec2(sqrt(md), sqrt(sd) - sqrt(md));
}

float fluidField(vec2 p, float t, float w, out float caustic) {
  vec2 q = p;
  float amp = 0.55;
  float h = 0.0;
  for (int i = 0; i < 3; i++) {
    q = rot2(0.55 + float(i) * 0.25) * q;
    q += w * 0.35 * vec2(sin(q.y * 1.7 + t * 0.65), cos(q.x * 1.6 - t * 0.55));
    h += amp * (0.5 + 0.5 * sin(q.x * 1.9 + sin(q.y * 1.5 + t * 0.45)));
    q *= 1.45;
    amp *= 0.52;
  }
  vec2 v = voronoi(p * 1.35 + q * 0.22, t * 0.8);
  caustic = smoothstep(0.28, 0.0, v.y);
  float ridge = smoothstep(0.0, 0.85, v.x);
  return h * 0.65 + ridge * 0.45 - caustic * 0.18;
}

vec3 bioPalette(float x, float shift) {
  return 0.5 + 0.5 * cos(6.28318 * (x + shift + vec3(0.0, 0.18, 0.42)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / max(RENDERSIZE.y, 1.0);
  float t = TIME * speed;
  float breath = 1.0 + pulse * 0.22 * sin(t * 1.85 + length(uv) * 1.5);

  vec2 p = uv * scale;
  p = rot2(t * 0.07) * p;

  float c0 = 0.0;
  float cx = 0.0;
  float cy = 0.0;
  float eps = 0.018;
  float h = fluidField(p, t, warp * breath, c0);
  float hx = fluidField(p + vec2(eps, 0.0), t, warp * breath, cx);
  float hy = fluidField(p + vec2(0.0, eps), t, warp * breath, cy);

  vec3 n = normalize(vec3((h - hx) / eps * 0.28, (h - hy) / eps * 0.28, 1.0));
  vec3 v = normalize(vec3(-uv * 0.65, 1.0));
  vec3 l1 = normalize(vec3(cos(t * 0.42), sin(t * 0.36), 0.85));
  vec3 l2 = normalize(vec3(-sin(t * 0.31), cos(t * 0.48), 0.72));

  float diff = max(dot(n, l1), 0.0) * 0.65 + max(dot(n, l2), 0.0) * 0.35;
  float spec1 = pow(max(dot(n, normalize(l1 + v)), 0.0), 32.0);
  float spec2 = pow(max(dot(n, normalize(l2 + v)), 0.0), 20.0);
  float fresnel = pow(1.0 - max(dot(n, v), 0.0), 3.2);

  vec3 baseCol = bioPalette(h * 0.65 + c0 * 0.22 + t * 0.04, hueShift);
  vec3 rimCol = bioPalette(h * 0.45 + 0.32, hueShift);

  vec3 ferroObsidian = vec3(0.02, 0.03, 0.06) + baseCol * (0.14 + 0.38 * diff);
  vec3 biolum = baseCol * (c0 * 0.85 + fresnel * 0.95) * glow * breath;
  vec3 specular = mix(vec3(0.75, 0.92, 1.0), rimCol, 0.45) * (spec1 * 0.9 + spec2 * 0.55);

  vec3 col = ferroObsidian + biolum + specular;
  col = pow(max(col, vec3(0.0)), vec3(contrast));
  col = col / (1.0 + col * 0.32);
  float vig = smoothstep(1.35, 0.2, length(uv));
  col *= mix(0.65, 1.0, vig);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
