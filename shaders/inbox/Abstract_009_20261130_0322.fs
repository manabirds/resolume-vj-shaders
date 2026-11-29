/*{
  "DESCRIPTION": "Bioluminescent ferrofluid and Voronoi caustic surface for Layer 4 main visual loops.",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 },
    { "NAME": "warpDepth", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorSpread", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec2 hash22(vec2 p) {
  vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
  p3 += dot(p3, p3.yzx + 33.33);
  return fract((p3.xx + p3.yz) * p3.zy);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = dot(hash22(i) - 0.5, f);
  float b = dot(hash22(i + vec2(1.0, 0.0)) - 0.5, f - vec2(1.0, 0.0));
  float c = dot(hash22(i + vec2(0.0, 1.0)) - 0.5, f - vec2(0.0, 1.0));
  float d = dot(hash22(i + vec2(1.0, 1.0)) - 0.5, f - vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y) + 0.5;
}

float fbm(vec2 p, float t) {
  float v = 0.0;
  float a = 0.5;
  mat2 m = rot(0.55);
  for (int i = 0; i < 4; i++) {
    v += a * noise(p + vec2(t * 0.15, -t * 0.12));
    p = m * p * 2.03;
    a *= 0.5;
  }
  return v;
}

float voronoiRidge(vec2 x, float t) {
  vec2 n = floor(x);
  vec2 f = fract(x);
  float md = 8.0;
  float md2 = 8.0;
  for (int j = -1; j <= 1; j++) {
    for (int i = -1; i <= 1; i++) {
      vec2 g = vec2(float(i), float(j));
      vec2 o = hash22(n + g);
      o = 0.5 + 0.42 * sin(t * 0.7 + 6.2831 * o);
      vec2 r = g + o - f;
      float d = dot(r, r);
      if (d < md) {
        md2 = md;
        md = d;
      } else if (d < md2) {
        md2 = d;
      }
    }
  }
  return sqrt(md2) - sqrt(md);
}

vec3 palette(float t) {
  vec3 a = vec3(0.18, 0.25, 0.38);
  vec3 b = vec3(0.45, 0.48, 0.52);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.05, 0.28, 0.58) + hueShift;
  return a + b * cos(6.28318 * (c * t + d));
}

float mapHeight(vec2 p, float t) {
  float r = length(p);
  vec2 q = vec2(fbm(p * 0.9, t), fbm(p * 0.9 + vec2(5.2, 1.3), -t));
  vec2 warped = p + warpDepth * (q - 0.5);
  float ridge = voronoiRidge(warped * 1.35, t);
  float caustic = exp(-4.5 * ridge);
  float fluid = fbm(warped * 1.6 + q * 1.4, t * 0.8);
  float ripple = sin(r * 5.0 - t * 1.8) * 0.08 * pulse;
  return fluid * 0.75 + caustic * 0.45 + ripple;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed;
  vec2 p = uv * fluidScale;
  p *= rot(t * 0.08);
  float h = mapHeight(p, t);
  vec2 e = vec2(0.015, 0.0);
  vec3 n = normalize(vec3(
    mapHeight(p + e.xy, t) - h,
    mapHeight(p + e.yx, t) - h,
    0.045
  ));
  vec3 viewDir = normalize(vec3(-uv * 0.4, 1.0));
  vec3 lightDir = normalize(vec3(cos(t * 0.4) * 0.6, sin(t * 0.35) * 0.6, 0.85));
  float diff = max(dot(n, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, n), viewDir), 0.0), 22.0);
  float fresnel = pow(max(1.0 - max(dot(n, viewDir), 0.0), 0.0001), 2.5);
  float ridgeGlow = smoothstep(0.62, 1.08, h);
  vec3 baseCol = palette(h * colorSpread + fresnel * 0.35 + t * 0.03);
  vec3 deepBg = palette(hueShift + 0.15) * 0.12;
  vec3 col = mix(deepBg, baseCol * (0.35 + 0.85 * diff), smoothstep(0.25, 0.85, h));
  col += baseCol * fresnel * (0.75 + 0.6 * pulse) * glowIntensity;
  col += vec3(0.85, 0.95, 1.0) * spec * 0.65 * glowIntensity;
  col += palette(h * colorSpread + 0.42) * ridgeGlow * (0.45 + 0.7 * pulse) * glowIntensity;
  float vig = 1.0 - 0.38 * dot(uv, uv);
  col *= clamp(vig, 0.15, 1.0);
  col = col / (1.0 + col * 0.35);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}