/*{
  "DESCRIPTION": "Infinite sacred geometry mandala tunnel with luminous wireframe depth layers.",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Geometric"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "mandalaFold", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 }
  ]
}*/

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t, float shift) {
  return 0.5 + 0.5 * cos(6.2831853 * (t + shift + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float rUv = length(uv);
  float t = TIME * speed;
  float seg = 6.2831853 / max(3.0, floor(symmetry + 0.5));
  vec3 col = vec3(0.0);

  for (int i = 0; i < 7; i++) {
    float fi = float(i) / 7.0;
    float z = fract(fi + t * 0.22);
    float fade = smoothstep(0.0, 0.16, z) * (1.0 - smoothstep(0.68, 1.0, z));
    float persp = tunnelDepth / (z * 3.2 + 0.18);

    vec2 p = uv * persp;
    float dir = mod(float(i), 2.0) * 2.0 - 1.0;
    p = rot(t * 0.18 * dir + fi * 1.5707963) * p;

    float r = length(p);
    float a = atan(p.y, p.x + 0.00001);
    a = abs(mod(a, seg) - 0.5 * seg);
    vec2 q = vec2(cos(a), sin(a)) * r;

    float breath = 1.0 + 0.12 * pulse * sin(t * 2.0 + z * 6.2831853);
    float poly = abs(q.x - 0.72 * breath);
    float petal = abs(length(q - vec2(0.45 * mandalaFold, 0.24)) - 0.30);
    float lattice = abs(abs(q.x - 0.36) + abs(q.y) - 0.26 * mandalaFold);
    float ring = abs(r - 0.50 * breath);

    float d = min(min(poly, petal), min(lattice, ring));
    float wire = (0.0075 * glowIntensity) / (d + 0.0055);
    float halo = exp(-d * 9.0) * 0.35 * glowIntensity;

    vec3 layerCol = palette(z * 0.45 + r * 0.12, hueShift);
    col += layerCol * (wire + halo) * fade * (0.75 + 0.35 * pulse);
  }

  vec3 core = palette(0.15 - t * 0.05, hueShift) * exp(-rUv * 3.0) * (0.28 + 0.35 * pulse);
  col += core;
  col = col / (1.0 + col * 0.45);
  col = pow(max(col, vec3(0.0001)), vec3(0.92));

  gl_FragColor = vec4(col, 1.0);
}
