/*{
  "DESCRIPTION": "Minimalist brutalist monolithic corridor and hydraulic grid for Techno Layer 2 backgrounds.",
  "CREDIT": "Resolume VJ Shader",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentMix", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cameraTilt", "TYPE": "float", "DEFAULT": 0.2, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

vec3 shiftHue(vec3 col, float shift) {
  float a = shift * 6.2831853;
  vec3 k = vec3(0.57735);
  float c = cos(a);
  return col * c + cross(k, col) * sin(a) + k * dot(k, col) * (1.0 - c);
}

float sdBox(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

vec2 mapScene(vec3 p) {
  float gs = max(gridScale, 0.25);
  vec3 sp = p * gs;
  float cell = 4.0;
  vec3 q = sp;
  q.y = mod(sp.y + cell * 0.5, cell) - cell * 0.5;
  q.z = mod(sp.z + cell * 0.5, cell) - cell * 0.5;

  vec3 mp = vec3(abs(sp.x) - 2.6, q.y, q.z);
  float pillar = sdBox(mp, vec3(0.95, 1.45, 0.75));
  float beam = sdBox(vec3(abs(sp.x) - 1.9, abs(q.y) - 1.55, q.z), vec3(0.42, 0.14, 1.95));
  float rib = sdBox(vec3(abs(sp.x) - 2.15, q.y, q.z), vec3(0.18, 1.95, 0.12));
  float arch = min(pillar, min(beam, rib));

  float slit = sdBox(vec3(abs(sp.x) - 1.63, q.y, q.z), vec3(0.04, 0.55, 0.06));
  float d = min(arch, slit) / gs;
  float matId = (slit < arch) ? 1.0 : 0.0;
  return vec2(d, matId);
}

vec3 calcNormal(vec3 p) {
  vec2 e = vec2(0.004, 0.0);
  return normalize(vec3(
    mapScene(p + e.xyy).x - mapScene(p - e.xyy).x,
    mapScene(p + e.yxy).x - mapScene(p - e.yxy).x,
    mapScene(p + e.yyx).x - mapScene(p - e.yyx).x
  ));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;

  vec3 ro = vec3(sin(t * 0.25) * 0.22, cos(t * 0.2) * 0.14, t * 2.2);
  vec3 rd = normalize(vec3(uv, 1.35));
  rd.xy = rot2(cameraTilt * 0.35 + sin(t * 0.18) * 0.06) * rd.xy;
  rd.xz = rot2(sin(t * 0.15) * 0.08) * rd.xz;

  float dist = 0.0;
  float matId = 0.0;
  float glow = 0.0;
  int steps = 0;

  for (int i = 0; i < 64; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapScene(p);
    if (res.y > 0.5) {
      glow += 0.016 / (0.045 + abs(res.x));
    }
    if (res.x < 0.003 || dist > 36.0) {
      matId = res.y;
      break;
    }
    dist += res.x * 0.85;
    steps = i;
  }

  vec3 col = vec3(0.015, 0.017, 0.02);
  vec3 accent = shiftHue(vec3(0.95, 0.28, 0.12), hueShift);
  float pulseWave = 0.35 + 0.65 * pulse + 0.12 * sin(t * 1.4);

  if (dist < 36.0) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p);
    vec3 ldir = normalize(vec3(0.4, 0.7, -0.5));
    float diff = max(dot(n, ldir), 0.0);
    float rim = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);
    float ao = 1.0 - float(steps) / 64.0;

    float grid = smoothstep(0.04, 0.0, abs(fract(p.y * gridScale) - 0.5) - 0.46)
               + smoothstep(0.04, 0.0, abs(fract(p.z * gridScale) - 0.5) - 0.46);
    vec3 concrete = vec3(0.08, 0.085, 0.09) + vec3(0.32) * diff * ao + vec3(0.14) * rim;
    concrete -= vec3(0.05) * clamp(grid, 0.0, 1.0);

    vec3 slitCol = mix(vec3(0.95), accent, accentMix) * (1.2 + pulseWave * 1.3);
    col = mix(concrete, slitCol, step(0.5, matId));

    float fog = exp(-dist * (0.045 + contrast * 0.03));
    col = mix(vec3(0.015, 0.017, 0.02), col, fog);
  }

  col += mix(vec3(0.85), accent, accentMix) * glow * 0.05 * pulseWave;
  col = pow(max(col, 0.0), vec3(0.95 / max(contrast, 0.2)));
  float vig = 1.0 - dot(uv * 0.45, uv * 0.45);
  col *= clamp(vig, 0.35, 1.0);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
