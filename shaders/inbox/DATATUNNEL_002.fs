/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DATATUNNEL_002: Sunset Magenta & Deep Violet Data Tunnel with 5-layer hexagonal rotating rings, faceted diamond glass shards with specular crosslines, high-speed radial warp streaks, chromatic aberration, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATATUNNEL", "TUNNEL", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uShardAmt", "LABEL": "Glass Shards", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Sunset Glow", "TYPE": "float", "DEFAULT": 1.26, "MIN": 0.3, "MAX": 2.5 },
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

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

float sdDiamond(vec2 p, vec2 b) {
  p = abs(p);
  float h = clamp((-2.0 * b.x * p.x + 2.0 * b.y * p.y) / (b.x * b.x + b.y * b.y + 1e-5), -1.0, 1.0);
  vec2 q = p - 0.5 * vec2(b.x * (1.0 - h), b.y * (1.0 + h));
  return length(q) * sign(p.x * b.y + p.y * b.x - b.x * b.y);
}

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 20.0);
  float wideGlow = exp(-max(d, 0.0) * 5.0);
  return color * (core * 1.22 + midGlow * 0.56 + wideGlow * 0.22);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Forward surge + subtle horizon pitch drift
  float zoom = 1.0 - uAudioBass * 0.12;
  vec2 p = uv * zoom;
  p.y += sin(t * 0.4) * 0.04;
  p *= rot2(sin(t * 0.25) * 0.06);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Sunset magenta -> deep violet atmospheric gradient
  vec3 deepViolet = vec3(0.055, 0.012, 0.140);
  vec3 midMagenta = vec3(0.56, 0.07, 0.36);
  vec3 sunsetCore = vec3(1.48, 0.56, 0.24);
  vec3 col = mix(midMagenta * 0.72, deepViolet, smoothstep(0.06, 0.92, r));
  col += sunsetCore * exp(-r * 3.6) * (0.62 + uAudioBass * 0.35);

  float hiBoost = 1.0 + uAudioHigh * 0.76;
  vec3 hotPink = vec3(1.56, 0.22, 0.78);
  vec3 warmGold = vec3(1.58, 1.12, 0.48);

  // High-speed radial warp streaks (denser & faster than DATATUNNEL_001)
  float raySeg = floor((a + PI) / (2.0 * PI) * 72.0);
  float rayRnd = hash21(vec2(raySeg, 13.7));
  float rayPhase = fract(r * 2.1 - t * (1.8 + rayRnd * 1.9 + uAudioBass * 0.8) + rayRnd);
  float rayMask = smoothstep(0.018, 0.0, abs(fract((a + PI) / (2.0 * PI) * 72.0) - 0.5) - 0.045);
  float rayLen = smoothstep(0.22, 0.0, abs(rayPhase - 0.5));
  col += mix(hotPink, warmGold, fract(rayRnd * 5.3)) * rayMask * rayLen * step(0.32, rayRnd) * smoothstep(0.06, 0.30, r) * 0.56 * hiBoost;

  // 5-layer rotating hexagonal depth rings
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float ringZ = fract(t * 0.42 + fi * 0.20);
    float rad = mix(0.06, 1.18, ringZ * ringZ) * (1.0 + uAudioBass * 0.06);
    float rotDir = mod(fi, 2.0) < 0.5 ? 1.0 : -1.0;
    vec2 hp = p * rot2(t * 0.28 * rotDir + fi * 0.42);
    float dHex = abs(sdHexagon(hp, rad)) - 0.005 * mix(0.5, 2.0, ringZ);
    float fade = smoothstep(0.0, 0.14, ringZ) * (1.0 - smoothstep(0.76, 1.0, ringZ));
    vec3 hCol = mix(warmGold, hotPink, ringZ);
    col += multiGlow(dHex, px * 1.8, hCol, hiBoost) * fade * 0.72;
  }

  // Faceted diamond glass shards flying toward camera with RGB edge split
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float rnd = hash21(vec2(fi, 27.91));
    float z = fract(t * (0.56 + 0.32 * rnd + uAudioBass * 0.24) + rnd);
    float ang = rnd * 6.2831 + cos(t * 0.45 + fi) * 0.28;
    float spread = mix(0.04, 0.96, z * z);
    vec2 pos = vec2(cos(ang), sin(ang)) * spread;

    float size = mix(0.018, 0.125, z * z) * (0.65 + 0.35 * uShardAmt);
    vec2 sp = (p - pos) * rot2(-t * (1.4 + rnd * 2.1) + rnd * 6.28);
    vec2 dim = vec2(size * 1.15, size * 0.58);

    float ca = (0.002 + z * 0.014) * (0.5 + uAudioHigh * 0.9);
    vec2 dir = normalize(p + vec2(0.0001));

    float dG = sdDiamond(sp, dim);
    float dEdge = abs(dG) - size * 0.08;
    float dR = abs(sdDiamond(sp + dir * ca, dim)) - size * 0.08;
    float dB = abs(sdDiamond(sp - dir * ca, dim)) - size * 0.08;
    float facet = abs(sp.x) < size * 0.95 ? abs(sp.y) - size * 0.02 : 1.0;

    float sFade = smoothstep(0.02, 0.18, z) * (1.0 - smoothstep(0.82, 1.0, z)) * step(0.1, uShardAmt);
    float glassFill = smoothstep(0.01, -0.02, dG) * 0.22;
    float cG = 1.0 - smoothstep(0.0, px * 1.8, min(dEdge, facet));
    float cR = 1.0 - smoothstep(0.0, px * 1.8, dR);
    float cB = 1.0 - smoothstep(0.0, px * 1.8, dB);
    float halo = exp(-max(dEdge, 0.0) * 18.0) * 0.45;

    vec3 shardCol = vec3(cR * 1.5, cG * 0.85, cB * 1.25) * hiBoost + hotPink * (halo + glassFill);
    col += shardCol * sFade * 0.72 * min(uShardAmt, 1.2);
  }

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
