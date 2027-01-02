/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_001: Cyber Voxel Cube & Circular Gear Chamber with lightweight raymarched 3x3x3 exploding core cube (44 steps), dark metallic bevels, emissive cyan faces, background polar gear chambers, floating bokeh particles, Cosine Palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uExplode", "LABEL": "Cube Explode", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.2 },
    { "NAME": "uGlowGain", "LABEL": "Cyan Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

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

float hash31(vec3 p) {
  p = fract(p * 0.1031);
  p += dot(p, p.yzx + 33.33);
  return fract((p.x + p.y) * p.z);
}

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

float sdRoundBox(vec3 p, vec3 b, float r) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r;
}

// 3x3x3 voxel cube with bounded repetition & explode offset
vec2 mapCube(vec3 p, float t, float explodeAmt) {
  p.xz *= rot2(t * 0.42);
  p.xy *= rot2(t * 0.28 + sin(t * 0.5) * 0.15);

  float spacing = 0.52;
  vec3 id = clamp(floor(p / spacing + 0.5), -1.0, 1.0);
  float rnd = hash31(id + 3.17);

  // Periodic explode wave driven by uExplode + uAudioBass
  float wave = 0.5 + 0.5 * sin(t * 1.4 + rnd * 6.2831);
  float push = (explodeAmt * 0.38 * wave + uAudioBass * 0.24) * (0.45 + 0.55 * rnd);
  vec3 dir = normalize(id + vec3(0.0001));
  vec3 localP = p - id * spacing - dir * push * (length(id) > 0.1 ? 1.0 : 0.0);

  // Slight per-subcube spin when exploded
  if (push > 0.05) {
    localP.yz *= rot2(push * (rnd - 0.5) * 1.2);
  }

  float d = sdRoundBox(localP, vec3(0.185), 0.03);

  // Material ID: 1.0 = emissive cyan core block, 0.0 = dark metallic block
  float isGlow = step(0.56, fract(rnd * 3.17 + floor(t * 0.65) * 0.23));
  return vec2(d, isGlow);
}

vec3 calcNormal(vec3 p, float t, float explodeAmt) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.002;
  vec3 n =
    k.xyy * mapCube(p + k.xyy * h, t, explodeAmt).x +
    k.yyx * mapCube(p + k.yyx * h, t, explodeAmt).x +
    k.yxy * mapCube(p + k.yxy * h, t, explodeAmt).x +
    k.xxx * mapCube(p + k.xxx * h, t, explodeAmt).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Deep obsidian-navy base
  vec3 col = vec3(0.006, 0.012, 0.028);
  vec3 cyanMain = cosPalette(
    TIME * 0.06,
    vec3(0.12, 0.68, 0.92),
    vec3(0.10, 0.24, 0.30),
    vec3(1.0),
    vec3(0.45, 0.20, 0.05)
  );
  vec3 cyanHot = vec3(0.35, 1.15, 1.65);

  // Background: Top & bottom circular gear chambers (lightweight 2.5D polar rings)
  for (int side = -1; side <= 1; side += 2) {
    float sy = float(side);
    vec2 gUv = vec2(uv.x, (uv.y - sy * 0.72) * 2.1);
    float gr = max(length(gUv), 0.0005);
    float ga = atan(gUv.y, gUv.x);

    float gearWave = 0.025 * sin(ga * 24.0 + t * sy * (0.45 + uAudioBass * 0.25));
    float dRing1 = abs(gr - (0.58 + gearWave));
    float dRing2 = abs(gr - 0.44);
    float ticks = smoothstep(0.65, 0.95, abs(sin(ga * 36.0 - t * sy * 0.3)));

    float r1 = exp(-dRing1 * 28.0) * 0.55 + (1.0 - smoothstep(0.0, px * 2.2, dRing1 - 0.005)) * 0.45;
    float r2 = exp(-dRing2 * 36.0) * 0.4 * ticks;
    float chamberGlow = exp(-gr * 1.9) * 0.22;
    col += (cyanMain * (r1 + r2) + vec3(0.04, 0.28, 0.55) * chamberGlow) * (0.85 + uAudioBass * 0.25);
  }

  // Lightweight raymarching for the 3x3x3 hero cube (max 44 steps)
  float camZ = -3.35 + uAudioBass * 0.28;
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.35));

  float dist = 0.0;
  float minD = 1e5;
  float matGlow = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapCube(p, t, uExplode);
    minD = min(minD, res.x);
    if (res.x < 0.0025) {
      matGlow = res.y;
      hit = true;
      break;
    }
    dist += res.x;
    if (dist > 7.5) break;
  }

  float hiBoost = 1.0 + uAudioHigh * 0.72;

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uExplode);
    vec3 lDir = normalize(vec3(0.6, 0.85, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));

    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 32.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 3.0);

    // Dark gunmetal body
    vec3 metal = vec3(0.025, 0.048, 0.088) * (0.28 + 0.72 * diff);
    metal += cyanHot * spec * 0.65 * hiBoost;
    metal += cyanMain * rim * 1.15 * hiBoost;

    // Emissive cyan blocks
    vec3 emissive = cyanHot * (1.25 + 0.55 * rim) * hiBoost * matGlow;
    col = mix(col, metal + emissive, smoothstep(7.5, 2.0, dist));
  } else {
    // Subtle outer halo around the hero cube silhouette
    col += cyanMain * exp(-max(minD, 0.0) * 14.0) * 0.35 * (1.0 + uAudioBass * 0.3);
  }

  // Foreground floating cyan bokeh particles (2 lightweight layers)
  for (int layer = 0; layer < 2; layer++) {
    float lf = float(layer);
    float sc = 4.2 + lf * 2.8;
    vec2 pUv = uv * sc;
    pUv.y -= t * (0.28 + lf * 0.16);
    pUv.x += sin(t * 0.3 + lf * 2.1) * 0.35;

    vec2 cid = floor(pUv);
    vec2 cf = fract(pUv) - 0.5;
    float prnd = hash21(cid + lf * 29.13);
    vec2 off = vec2((prnd - 0.5) * 0.45, (fract(prnd * 5.7) - 0.5) * 0.45);
    float pd = length(cf - off);
    float size = 0.04 + 0.08 * fract(prnd * 9.3);
    float bokeh = smoothstep(size, size * 0.18, pd) * step(0.68, prnd);
    float sparkle = 0.7 + 0.3 * sin(t * 3.5 + prnd * 6.28) + uAudioHigh * 0.75;
    col += cyanHot * bokeh * 0.48 * sparkle * exp(-lf * 0.3);
  }

  // Apply glow gain
  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
