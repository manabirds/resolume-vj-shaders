/*{
  "DESCRIPTION": "Infinite sacred geometry polygonal tunnel and glowing mandala for Layer 4 main visual loops.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Sacred Geometry", "Tunnel", "Mandala"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0},
    {"NAME": "twist", "TYPE": "float", "DEFAULT": 0.45, "MIN": -2.0, "MAX": 2.0},
    {"NAME": "wireDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0},
    {"NAME": "glow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0}
  ]
}*/

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  return 0.5 + 0.5 * cos(6.2831853 * (t + vec3(0.0, 0.33, 0.67)));
}

float sacredDist(vec2 p, float sides, float density) {
  float a = atan(p.y, p.x);
  float sector = 6.2831853 / sides;
  a = abs(mod(a, sector) - 0.5 * sector);
  vec2 fp = vec2(cos(a), sin(a)) * length(p);

  float poly = abs(fp.x - 0.58);
  float ring = abs(length(fp) - 0.78);
  float petals = abs(length(fp - vec2(0.58, 0.0)) - 0.58);
  float innerStar = abs(fp.x * 0.866 + fp.y * 0.5 - 0.36);
  float lattice = abs(fract(fp.x * density) - 0.5) / density;

  float d = min(poly, ring);
  d = min(d, petals);
  d = min(d, innerStar);
  d = min(d, max(lattice, abs(fp.x - 0.58) - 0.22));
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float t = TIME * speed;
  float breath = 1.0 + 0.12 * pulse * sin(TIME * 1.8);
  float sides = floor(symmetry + 0.5);

  vec3 col = vec3(0.02, 0.01, 0.05) * (1.2 - r * 0.5);
  float aura = 0.06 / (r + 0.18);
  col += palette(hueShift + t * 0.04) * aura * 0.25 * (1.0 + 0.4 * pulse);

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float z = fract(fi / 6.0 - t * 0.22);
    float fade = smoothstep(0.0, 0.22, z) * smoothstep(1.0, 0.68, z);
    float scale = exp2(mix(3.2, -2.6, z)) * breath;

    vec2 p = uv * scale;
    p *= rot(z * twist * 2.5 + t * 0.14 + fi * 0.25);

    float d = sacredDist(p, sides, wireDensity);
    float lineGlow = (0.0085 * glow) / (d + 0.0045);
    float softHalo = (0.03 * glow) / (d + 0.06);

    vec3 layerCol = palette(hueShift + z * 0.45 + fi * 0.08 + t * 0.05);
    float intensity = (lineGlow + softHalo * 0.35) * fade * (0.85 + 0.35 * pulse);
    col += layerCol * intensity;
  }

  col = col / (1.0 + col * 0.55);
  col *= smoothstep(1.35, 0.25, r);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
