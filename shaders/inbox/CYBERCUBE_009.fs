/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_009: Exploded Geodesic Reactor (raymarched 44 steps) with octant-split beveled armor plates expanding on bass beats around a blazing magenta/gold octahedron plasma core, sharp diamond framing HUD, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Spin Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSplit", "LABEL": "Plate Split", "TYPE": "float", "DEFAULT": 0.16, "MIN": 0.04, "MAX": 0.45 },
    { "NAME": "uGlowGain", "LABEL": "Reactor Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdOcta(vec3 p, float s) {
  p = abs(p);
  return (p.x + p.y + p.z - s) * 0.57735027;
}

float sdBox(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

vec2 mapReactor(vec3 p, float t, float splitAmt, float bass) {
  p.xz *= rot2(t * 0.46);
  p.xy *= rot2(t * 0.28);

  // Inner spinning octahedron plasma core
  vec3 cp = p;
  cp.xz *= rot2(-t * 1.1);
  float dCore = sdOcta(cp, 0.52 + bass * 0.12);

  // 8 octant-split armor plates
  float sep = splitAmt + 0.09 * sin(t * 1.6) + bass * 0.22;
  vec3 ap = abs(p) - vec3(0.42 + sep * 0.55);
  float dArmor = max(sdBox(ap, vec3(0.28)), sdOcta(ap, 0.46)) - 0.025;

  return dCore < dArmor ? vec2(dCore, 2.0) : vec2(dArmor, 1.0);
}

vec3 calcNormal(vec3 p, float t, float splitAmt, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapReactor(p + k.xyy * h, t, splitAmt, bass).x +
    k.yyx * mapReactor(p + k.yyx * h, t, splitAmt, bass).x +
    k.yxy * mapReactor(p + k.yxy * h, t, splitAmt, bass).x +
    k.xxx * mapReactor(p + k.xxx * h, t, splitAmt, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec3 col = vec3(0.012, 0.006, 0.018);
  vec3 magenta = vec3(1.62, 0.14, 0.96);
  vec3 gold = vec3(1.62, 1.18, 0.24);
  vec3 darkMetal = vec3(0.06, 0.05, 0.09);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Sharp rotated diamond framing HUD
  float dDia = abs((abs(uv.x) + abs(uv.y)) * 0.7071 - 0.39) - 0.002;
  col += gold * (1.0 - smoothstep(0.0, px * 1.8, dDia)) * 0.42;

  vec3 ro = vec3(0.0, 0.0, -3.5 + uAudioBass * 0.26);
  vec3 rd = normalize(vec3(uv, 1.4));
  float dist = 0.0;
  float minCore = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapReactor(p, t, uSplit, uAudioBass);
    if (res.y > 1.5) minCore = min(minCore, res.x);
    if (res.x < 0.003) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.82;
    if (dist > 7.8) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uSplit, uAudioBass);
    vec3 lDir = normalize(vec3(0.6, 0.75, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 48.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.3);

    vec3 armorCol = darkMetal + vec3(0.95, 0.85, 1.05) * (0.35 * diff + 1.15 * spec) * hiBoost + magenta * rim * 1.1 * hiBoost;
    vec3 coreCol = mix(magenta, gold, 0.5 + 0.5 * sin(p.y * 8.0 - t * 4.0)) * (0.95 + 0.75 * diff) * hiBoost;
    col = mix(col, matId > 1.5 ? coreCol : armorCol, smoothstep(7.8, 2.0, dist));
  }
  col += magenta * exp(-max(minCore, 0.0) * 16.0) * 0.45 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
