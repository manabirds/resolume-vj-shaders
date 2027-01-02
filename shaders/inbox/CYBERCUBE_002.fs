/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERCUBE_002: Rotating Wireframe Octahedron & Dual Gyroscopic Outer Rings (raymarched 44 steps) with glowing amber core crystal, left/right vertical telemetry HUD bars, ember sparks, amber/white lighting, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERCUBE", "OBJECT", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Motion Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uRingTilt", "LABEL": "Gyro Ring Tilt", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Amber Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdTorus(vec3 p, vec2 t) {
  vec2 q = vec2(length(p.xz) - t.x, p.y);
  return length(q) - t.y;
}

float sdOctahedron(vec3 p, float s) {
  p = abs(p);
  return (p.x + p.y + p.z - s) * 0.57735027;
}

// Wireframe octahedron edges + glowing core + dual outer gyroscopic rings
// Returns (distance, matId): 1.0 = amber wireframe/core, 2.0 = white hot rings
vec2 mapScene(vec3 p, float t, float tilt, float bass) {
  // Inner spinning wireframe octahedron
  vec3 op = p;
  op.xz *= rot2(-t * 0.72);
  op.yz *= rot2(t * 0.45);

  float octScale = 0.78 + bass * 0.14;
  float dOct = abs(sdOctahedron(op, octScale));

  // Cut triangular faces away to leave sharp structural wireframe edges
  vec3 ap = abs(op);
  float faceCut = max(min(ap.x, min(ap.y, ap.z)) - 0.048, -0.01);
  float dWire = max(dOct - 0.032, -faceCut + 0.012);

  // Also add clean solid inner diamond core crystal
  float dCore = sdOctahedron(op, 0.28 + bass * 0.08);
  float dInner = min(dWire, dCore);
  float matInner = dCore < dWire ? 2.0 : 1.0;

  // Outer Gyro Ring 1 (tilted X/Z)
  vec3 r1p = p;
  r1p.xy *= rot2(0.45 + tilt * 0.55);
  r1p.xz *= rot2(t * 0.52);
  r1p.yz *= rot2(sin(t * 0.4) * 0.35);
  float dRing1 = sdTorus(r1p, vec2(1.08 + bass * 0.10, 0.034));

  // Outer Gyro Ring 2 (orthogonal counter-rotating)
  vec3 r2p = p;
  r2p.yz *= rot2(-0.55 - tilt * 0.45 + t * 0.38);
  r2p.xz *= rot2(-t * 0.44);
  float dRing2 = sdTorus(r2p, vec2(1.32 + bass * 0.12, 0.022));

  vec2 res = vec2(dInner, matInner);
  if (dRing1 < res.x) res = vec2(dRing1, 2.0);
  if (dRing2 < res.x) res = vec2(dRing2, 1.0);
  return res;
}

vec3 calcNormal(vec3 p, float t, float tilt, float bass) {
  const vec2 k = vec2(1.0, -1.0);
  const float h = 0.0025;
  vec3 n =
    k.xyy * mapScene(p + k.xyy * h, t, tilt, bass).x +
    k.yyx * mapScene(p + k.yyx * h, t, tilt, bass).x +
    k.yxy * mapScene(p + k.yxy * h, t, tilt, bass).x +
    k.xxx * mapScene(p + k.xxx * h, t, tilt, bass).x;
  return normalize(n + vec3(0.0, 0.0, -1e-6));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Warm obsidian-bronze base
  vec3 col = vec3(0.022, 0.014, 0.007);
  vec3 amberCol = vec3(1.56, 0.86, 0.14);
  vec3 whiteHot = vec3(1.60, 1.52, 1.38);
  vec3 copperDim = vec3(0.68, 0.30, 0.06);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Background: subtle radial amber halo behind core
  float r = max(length(uv), 0.0005);
  col += copperDim * exp(-r * 2.8) * (0.35 + uAudioBass * 0.25);

  // Left & Right VERTICAL HUD telemetry bars (no top/bottom gear chambers)
  float sideX = abs(uv.x);
  if (sideX > 0.54) {
    float barColIdx = floor((sideX - 0.54) * 18.0);
    float barF = abs(fract((sideX - 0.54) * 18.0) - 0.5);
    float barOn = step(barF, 0.28) * step(barColIdx, 4.0);
    float barH = 0.16 + 0.26 * (0.5 + 0.5 * sin(t * (2.6 + barColIdx * 0.7) + barColIdx * 1.9 + sign(uv.x))) + uAudioBass * 0.14;
    float segY = step(0.18, fract(uv.y * 20.0 - sign(uv.y) * t * 0.6));
    float withinH = smoothstep(barH, barH - 0.02, abs(uv.y));
    float dRail = abs(sideX - 0.54) - 0.003;
    col += amberCol * barOn * segY * withinH * 0.52 * hiBoost;
    col += whiteHot * (1.0 - smoothstep(0.0, px * 1.8, dRail)) * step(abs(uv.y), 0.44) * 0.42;

    // Fine outer horizontal datum ticks
    float tickY = smoothstep(0.84, 0.98, abs(sin(uv.y * 42.0)));
    float tickBand = step(0.82, sideX) * (1.0 - step(0.88, sideX));
    col += amberCol * tickY * tickBand * 0.35;
  }

  // Lightweight raymarching (max 44 steps)
  float camZ = -3.65 + uAudioBass * 0.32;
  vec3 ro = vec3(0.0, 0.0, camZ);
  vec3 rd = normalize(vec3(uv, 1.38));

  float dist = 0.0;
  float minD = 1e5;
  float matId = 0.0;
  bool hit = false;

  for (int i = 0; i < 44; i++) {
    vec3 p = ro + rd * dist;
    vec2 res = mapScene(p, t, uRingTilt, uAudioBass);
    minD = min(minD, res.x);
    if (res.x < 0.003) {
      matId = res.y;
      hit = true;
      break;
    }
    dist += res.x * 0.92;
    if (dist > 8.0) break;
  }

  if (hit) {
    vec3 p = ro + rd * dist;
    vec3 n = calcNormal(p, t, uRingTilt, uAudioBass);
    vec3 lDir = normalize(vec3(-0.6, 0.8, -0.7));
    vec3 vDir = -rd;
    vec3 hDir = normalize(lDir + vDir + vec3(0.0001));

    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(n, hDir), 0.0), 36.0);
    float rim = pow(1.0 - max(dot(n, vDir), 0.0), 2.8);

    vec3 baseEmit = matId > 1.5 ? whiteHot : amberCol;
    vec3 darkMetal = vec3(0.08, 0.042, 0.015) * (0.32 + 0.68 * diff);
    vec3 shaded = darkMetal + baseEmit * (0.28 * diff + 1.25 * pow(rim, 2.2)) * hiBoost + whiteHot * spec * 0.85;
    col = mix(col, shaded, smoothstep(8.0, 2.2, dist));
  } else {
    // Crisp silhouette bloom around wireframe & gyro rings
    col += amberCol * exp(-max(minD, 0.0) * 28.0) * 0.42 * hiBoost;
  }

  // Rising warm ember sparks
  for (int layer = 0; layer < 2; layer++) {
    float lf = float(layer);
    float sc = 5.5 + lf * 3.5;
    vec2 pUv = uv * sc;
    pUv.y -= t * (0.55 + lf * 0.35);
    pUv.x += sin(t * 0.8 + lf * 3.1 + pUv.y * 0.4) * 0.25;
    vec2 cid = floor(pUv);
    vec2 cf = fract(pUv) - 0.5;
    float rnd = hash21(cid + lf * 41.2);
    vec2 off = vec2((rnd - 0.5) * 0.5, (fract(rnd * 6.1) - 0.5) * 0.5);
    float spark = smoothstep(0.06, 0.01, length(cf - off)) * step(0.72, rnd);
    col += mix(amberCol, whiteHot, fract(rnd * 3.7)) * spark * 0.55 * hiBoost;
  }

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
