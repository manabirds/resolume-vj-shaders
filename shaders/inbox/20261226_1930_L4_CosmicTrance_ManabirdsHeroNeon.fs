/*{
  "DESCRIPTION": "Cosmic Trance 3D neon geometric tunnel (inverted triangles, squares, circles) with nebula and starfield — Manabirds Hero Edition.",
  "CREDIT": "VJ Manabirds",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator", "CosmicTrance"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.4, "MAX": 2.2 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

#define PI 3.14159265359
#define TAU 6.28318530718

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float hash(vec2 p) {
  return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
    mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x),
    u.y
  );
}

float fbm3(vec2 p) {
  float v = 0.0;
  float a = 0.5;
  mat2 m = mat2(0.8, 0.6, -0.6, 0.8);
  for (int i = 0; i < 3; i++) {
    v += a * noise(p);
    p = m * p * 2.05;
    a *= 0.5;
  }
  return v;
}

// Regular N-gon distance (exact wireframe outline)
float sdPolygon(vec2 p, float r, float n) {
  float a = atan(p.y, p.x) + PI / n;
  float seg = TAU / n;
  float d = cos(floor(0.5 + a / seg) * seg - a) * length(p);
  return abs(d - r);
}

vec3 ringPalette(int idx) {
  int m = idx - (idx / 4) * 4;
  if (m == 0) return vec3(0.04, 0.78, 0.94); // Cyan
  if (m == 1) return vec3(0.68, 0.34, 0.98); // Purple
  if (m == 2) return vec3(0.24, 0.54, 0.98); // Blue
  return vec3(0.94, 0.30, 0.62);             // Magenta
}

void main() {
  vec2 uv = isf_FragNormCoord * 2.0 - 1.0;
  float aspect = RENDERSIZE.x / max(RENDERSIZE.y, 1.0);
  vec2 p = vec2(uv.x * aspect, uv.y);

  float t = TIME * speed;
  float beat = t * (138.0 / 60.0);
  float beatFrac = fract(beat);
  float kick = exp(-beatFrac * 6.5) * pulse;
  float stepPhase = floor(beat) + (1.0 - exp(-beatFrac * 7.5));

  // 1. Deep Cosmic Trance Nebula
  float r = length(p);
  float n1 = fbm3(p * 1.5 + vec2(t * 0.05, -t * 0.035));
  float n2 = fbm3(p * 2.6 - vec2(t * 0.06, t * 0.04) + n1);
  float shock = exp(-abs(r - (0.28 + (1.0 - min(kick, 1.0)) * 0.85)) * 6.0) * kick * 0.45;

  vec3 col = vec3(0.012, 0.008, 0.032);
  col += vec3(0.28, 0.09, 0.66) * smoothstep(0.26, 0.86, n1) * 0.55;
  col += vec3(0.04, 0.64, 0.88) * smoothstep(0.40, 0.90, n2) * (0.40 + kick * 0.22);
  col += vec3(0.76, 0.15, 0.58) * smoothstep(0.52, 0.94, n1 * n2 * 1.75) * 0.38;
  col += vec3(0.25, 0.85, 1.0) * shock;
  col *= smoothstep(2.1, 0.15, r);

  // 2. Warp Starfield
  vec2 sp = p * rot(stepPhase * 0.035);
  for (int layer = 0; layer < 2; layer++) {
    float fl = float(layer);
    vec2 grid = sp * (7.0 + fl * 5.0) + vec2(0.0, t * (0.15 + fl * 0.1));
    vec2 id = floor(grid);
    vec2 gv = fract(grid) - 0.5;
    float rnd = hash(id + fl * 19.3);
    if (rnd > 0.78) {
      vec2 off = (vec2(hash(id + 3.1), hash(id + 7.7)) - 0.5) * 0.65;
      float d = length(gv - off);
      float star = exp(-d * 28.0) * (0.65 + 0.35 * sin(t * 4.0 + rnd * 30.0));
      vec3 scol = mix(vec3(0.55, 0.85, 1.0), vec3(0.95, 0.55, 0.90), fract(rnd * 13.7));
      col += scol * star * 0.85;
    }
  }

  // 3. Radial Neon Laser Beams (Left / Right subtle horizon glow)
  float beamAng = abs(atan(p.y, abs(p.x)));
  float beam = exp(-beamAng * 12.0) * smoothstep(0.25, 1.4, abs(p.x)) * (0.28 + kick * 0.25);
  col += mix(vec3(0.45, 0.18, 0.92), vec3(0.08, 0.72, 0.96), 0.5 + 0.5 * sin(t * 0.7)) * beam;

  // 4. 3D Tunnel of Neon Inverted Triangles, Squares, and Circles
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float z = fract(fi / 8.0 + stepPhase * 0.06);
    float depth = 1.0 - z;
    float radius = (0.14 + pow(z, 1.55) * 1.15) * (1.0 + kick * 0.08);
    float fade = smoothstep(0.02, 0.22, z) * smoothstep(1.0, 0.80, z);

    float dir = (i - (i / 2) * 2 == 0) ? 1.0 : -1.0;
    int shapeType = i - (i / 5) * 5;
    float baseAngle = (shapeType == 0 || shapeType == 2) ? (PI * 0.5) : (shapeType == 4 ? 0.0 : PI * 0.25);
    vec2 rp = p * rot(baseAngle + dir * stepPhase * 0.14 + fi * 0.25);

    float d;
    if (shapeType == 0 || shapeType == 2) {
      d = sdPolygon(rp, radius, 3.0);
    } else if (shapeType == 4) {
      d = abs(length(rp) - radius);
    } else {
      d = sdPolygon(rp, radius, 4.0);
    }

    // Smooth Fresnel-like neon halo + crisp hot core
    float halo = exp(-d * 18.0) * 0.58 + exp(-d * 6.5) * 0.26;
    float core = exp(-d * 75.0) * 0.95;
    vec3 neonCol = ringPalette(i);
    col += (neonCol * halo + mix(neonCol, vec3(1.0), 0.88) * core) * fade * glowIntensity;
  }

  gl_FragColor = vec4(col, 1.0);
}
