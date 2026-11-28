/*{
  "DESCRIPTION": "Hypnotic sacred geometry polygonal tunnel with glowing fractal wireframes.",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "Sacred Geometry", "Tunnel"],
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0},
    {"NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0},
    {"NAME": "pulse", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "kaleidoSpin", "TYPE": "float", "DEFAULT": 0.25, "MIN": -1.0, "MAX": 1.0},
    {"NAME": "geometryFold", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0}
  ]
}*/

#define TAU 6.2831853

mat2 rot(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t) {
  return 0.5 + 0.5 * cos(TAU * (t + vec3(0.0, 0.33, 0.67)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;

  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float seg = max(3.0, floor(symmetry + 0.5));
  float sector = TAU / seg;
  a += t * kaleidoSpin * 0.4 + r * 0.35 * sin(t * 0.25);
  a = mod(a, sector);
  a = abs(a - 0.5 * sector);

  vec2 p = vec2(cos(a), sin(a)) * r;

  vec3 bgCol = palette(hueShift + 0.55) * (0.04 + 0.05 * exp(-r * 2.2));
  vec3 col = bgCol;

  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float z = fract(fi / 12.0 - t * 0.32 * tunnelDepth);
    float depth = 0.09 + z * 2.35;

    vec2 q = p * (1.25 / depth);
    q = rot(z * 1.4 * kaleidoSpin + fi * 0.22) * q;

    for (int j = 0; j < 3; j++) {
      q = abs(q) - vec2(0.40 + 0.18 * geometryFold);
      q = rot(0.785398 + geometryFold * 0.523598) * q;
    }

    float dCircle = abs(length(q) - 0.36);
    float dBox = abs(max(abs(q.x), abs(q.y)) - 0.30);
    float dDiag = abs(min(abs(q.x + q.y), abs(q.x - q.y)) * 0.707107 - 0.12);
    float wire = min(dCircle, min(dBox, dDiag));

    float glow = 0.0085 / (wire + 0.006);
    float fade = smoothstep(0.0, 0.18, z) * smoothstep(1.0, 0.22, z);
    float wave = 0.72 + 0.48 * pulse * sin(z * TAU - t * 2.0);

    vec3 layerCol = palette(hueShift + z * 0.45 + fi * 0.04);
    col += layerCol * glow * fade * wave * 0.15;
  }

  float core = 0.035 / (r + 0.085);
  col += palette(hueShift + 0.15) * core * (0.22 + 0.32 * pulse);

  col = col / (1.0 + col * 0.85);
  col = pow(max(col, vec3(0.0)), vec3(0.92));

  gl_FragColor = vec4(col, 1.0);
}
