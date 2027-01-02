/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DATATUNNEL_001: Cyber Data Tunnel & Flying Object Shards with bright sky-cyan to deep-blue atmospheric gradient, 4-layer HUD dial rings with ticks & arcs, radial speed lines, spiral ribbons, pseudo-3D flying triangular shards & data panels, chromatic aberration, Cosine Palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATATUNNEL", "TUNNEL", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uShardAmt", "LABEL": "Shard Density", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Sky Glow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.5 },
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

vec3 cosPalette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

// Multi-layer fake glow (tight halo so angular masks don't create pie wedges)
vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 28.0);
  float wideGlow = exp(-max(d, 0.0) * 14.0);
  return color * (core * 1.2 + midGlow * 0.55 + wideGlow * 0.16);
}

// Equilateral triangle SDF
float sdEqTriangle(vec2 p, float r) {
  const float k = 1.7320508;
  p.x = abs(p.x) - r;
  p.y = p.y + r / k;
  if (p.x + k * p.y > 0.0) p = vec2(p.x - k * p.y, -k * p.x - p.y) / 2.0;
  p.x -= clamp(p.x, -2.0 * r, 0.0);
  return -length(p) * sign(p.y);
}

// 2D box SDF
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Bass-driven breathing zoom and subtle camera drift
  float zoom = 1.0 - uAudioBass * 0.10;
  vec2 p = uv * zoom;
  p *= rot2(sin(t * 0.35) * 0.08);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Vivid sky-cyan to deep ocean-blue atmospheric gradient base
  vec3 deepBlue = vec3(0.015, 0.09, 0.28);
  vec3 skyCyan = vec3(0.08, 0.52, 0.88);
  vec3 horizonGlow = vec3(0.45, 0.88, 1.35);
  vec3 col = mix(skyCyan * 0.65, deepBlue, smoothstep(0.08, 0.95, r));
  col += horizonGlow * exp(-r * 3.8) * (0.65 + uAudioBass * 0.35);

  float hiBoost = 1.0 + uAudioHigh * 0.72;
  vec3 pureWhite = vec3(1.45, 1.52, 1.62);
  vec3 aquaHot = vec3(0.28, 1.15, 1.55);

  // Radial speed lines flying outward
  float raySeg = floor((a + PI) / (2.0 * PI) * 48.0);
  float rayRnd = hash21(vec2(raySeg, 7.13));
  float rayPhase = fract(r * 2.4 - t * (1.2 + rayRnd * 1.4 + uAudioBass * 0.6) + rayRnd);
  float rayMask = smoothstep(0.02, 0.0, abs(fract((a + PI) / (2.0 * PI) * 48.0) - 0.5) - 0.06);
  float rayLen = smoothstep(0.15, 0.0, abs(rayPhase - 0.5));
  col += aquaHot * rayMask * rayLen * step(0.42, rayRnd) * smoothstep(0.08, 0.35, r) * 0.45 * hiBoost;

  // Spiral luminous ribbons inside the tunnel
  float spiralA = a * 2.0 + 1.8 / r - t * 2.6;
  float dRibbon = abs(sin(spiralA)) * r * 0.42;
  col += multiGlow(dRibbon, px * 2.2, aquaHot, hiBoost) * smoothstep(0.05, 0.3, r) * exp(-r * 1.1) * 0.38;

  // Multi-layer HUD dial rings (ticks & segmented arcs)
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float ringZ = fract(t * 0.32 + fi * 0.25);
    float rad = mix(0.08, 1.12, ringZ * ringZ) * (1.0 + uAudioBass * 0.05);
    float rotDir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    float ra = a + t * (0.45 + fi * 0.12) * rotDir;

    float arcMask = smoothstep(-0.28, -0.10, sin(ra * (3.0 + fi) + fi * 1.7));
    float dRing = abs(r - rad) - 0.004 * mix(0.6, 2.2, ringZ);
    float fade = smoothstep(0.0, 0.15, ringZ) * (1.0 - smoothstep(0.75, 1.0, ringZ));
    float ringCore = (1.0 - smoothstep(0.0, px * 1.8, dRing)) * hiBoost;
    float ringGlow = exp(-max(dRing, 0.0) * 32.0);
    col += pureWhite * (ringCore * 1.15 * arcMask + ringGlow * 0.42 * (0.28 + 0.72 * arcMask)) * fade * 0.72;

    float ticks = smoothstep(0.72, 0.96, abs(sin(ra * (24.0 + fi * 8.0))));
    float dTick = abs(r - (rad + 0.025)) - 0.012;
    col += aquaHot * (1.0 - smoothstep(0.0, px * 2.0, dTick)) * ticks * fade * 0.45 * hiBoost;
  }

  // Pseudo-3D flying object shards (triangles & data panels) with matched edge chromatic aberration
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float rnd = hash21(vec2(fi, 19.37));
    float z = fract(t * (0.48 + 0.28 * rnd + uAudioBass * 0.22) + rnd);
    float ang = rnd * 6.2831 + sin(t * 0.4 + fi) * 0.25;
    float spread = mix(0.04, 0.95, z * z);
    vec2 pos = vec2(cos(ang), sin(ang)) * spread;

    float size = mix(0.015, 0.11, z * z) * (0.65 + 0.35 * uShardAmt);
    vec2 sp = (p - pos) * rot2(t * (1.2 + rnd * 1.8) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0));
    bool isTri = mod(fi, 2.0) < 0.5;

    float ca = (0.002 + z * 0.012) * (0.5 + uAudioHigh * 0.9);
    vec2 dir = normalize(p + vec2(0.0001));

    float dObj = isTri
      ? abs(sdEqTriangle(sp, size)) - size * 0.14
      : abs(sdBox(sp, vec2(size * 0.95, size * 0.52))) - size * 0.12;
    float dObjR = isTri
      ? abs(sdEqTriangle(sp + dir * ca, size)) - size * 0.14
      : abs(sdBox(sp + dir * ca, vec2(size * 0.95, size * 0.52))) - size * 0.12;
    float dObjB = isTri
      ? abs(sdEqTriangle(sp - dir * ca, size)) - size * 0.14
      : abs(sdBox(sp - dir * ca, vec2(size * 0.95, size * 0.52))) - size * 0.12;

    float sFade = smoothstep(0.02, 0.2, z) * (1.0 - smoothstep(0.82, 1.0, z)) * step(0.1, uShardAmt);

    float coreG = (1.0 - smoothstep(0.0, px * 1.8, dObj));
    float coreR = (1.0 - smoothstep(0.0, px * 1.8, dObjR));
    float coreB = (1.0 - smoothstep(0.0, px * 1.8, dObjB));
    float halo = exp(-max(dObj, 0.0) * 18.0) * 0.45;

    vec3 shardCol = vec3(coreR * 1.1, coreG * 1.35, coreB * 1.55) * hiBoost + aquaHot * halo;
    col += shardCol * sFade * 0.72 * min(uShardAmt, 1.2);
  }

  // Apply glow gain
  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
