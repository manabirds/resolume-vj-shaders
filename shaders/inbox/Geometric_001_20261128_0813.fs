/*{
  "DESCRIPTION": "Sacred geometry kaleidoscopic polygonal mandala tunnel for Layer 3 overlays",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Geometry", "Tunnel", "Overlay"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "depth", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5},
    {"NAME": "glow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 2.0},
    {"NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -1.5, "MAX": 1.5}
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot2D(float a) {
  float s = sin(a);
  float c = cos(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  vec3 a = vec3(0.5, 0.5, 0.5);
  vec3 b = vec3(0.5, 0.5, 0.5);
  vec3 c = vec3(1.0, 1.0, 1.0);
  vec3 d = vec3(0.0, 0.33, 0.67);
  return a + b * cos(TAU * (c * t + d));
}

vec2 foldSymmetry(vec2 p, float sides) {
  float sector = TAU / sides;
  float ang = atan(p.y, p.x);
  ang = mod(ang, sector) - 0.5 * sector;
  return length(p) * vec2(cos(ang), abs(sin(ang)));
}

float sacredSDF(vec2 p, float sides, float pScale) {
  vec2 fp = foldSymmetry(p, sides);
  float radius = 0.55 + pScale * 0.14;
  float poly = abs(fp.x - radius);
  float star = abs(length(fp - vec2(radius * 0.72, 0.0)) - radius * 0.38);
  float strut = abs(fp.y - fp.x * 0.57735);
  float ring = abs(length(p) - radius * 0.45);
  return min(min(poly, star), min(strut, ring));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float r = length(uv);
  float t = TIME * speed;
  float sides = floor(symmetry + 0.5);

  vec3 col = vec3(0.0);
  float frameFade = smoothstep(0.88, 0.12, r);

  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float z = fract(fi / 6.0 - t * 0.18);
    float scale = pow(2.15, (1.0 - z) * 2.8 * depth);
    float layerFade = smoothstep(0.0, 0.2, z) * smoothstep(1.0, 0.7, z);

    vec2 p = uv * scale;
    p *= rot2D(t * 0.25 + z * twist * PI + fi * 0.25);

    float d = sacredSDF(p, sides, pulse);
    float wire = (0.0065 * glow * (1.0 + pulse * 0.6)) / (d + 0.0035);
    wire = smoothstep(0.08, 1.8, wire) * wire;

    vec3 layerCol = palette(hueShift + z * 0.35 + fi * 0.08 + t * 0.04);
    col += layerCol * wire * layerFade;
  }

  float coreGlow = exp(-r * 7.5) * (0.18 + pulse * 0.35) * glow;
  col += palette(hueShift + t * 0.08) * coreGlow;
  col *= frameFade;
  col = max(col - 0.005, 0.0);

  float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), luma);
}
