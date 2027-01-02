/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DATATUNNEL_003: Mint-Emerald Cyber Matrix Tunnel with double-helix data dot streams, thin rung bridges, flying crosshair/plus shards with heavy foreground RGB chromatic aberration, counter-clockwise corkscrew motion, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATATUNNEL", "TUNNEL", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.22, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uShardAmt", "LABEL": "Cross Shards", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uChromaAmt", "LABEL": "FG Chroma Split", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Matrix Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

// Plus/crosshair shard SDF
float sdCross(vec2 p, float arm, float thick) {
  vec2 d1 = abs(p) - vec2(arm, thick);
  vec2 d2 = abs(p) - vec2(thick, arm);
  float b1 = length(max(d1, 0.0)) + min(max(d1.x, d1.y), 0.0);
  float b2 = length(max(d2, 0.0)) + min(max(d2.x, d2.y), 0.0);
  return min(b1, b2);
}

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 22.0);
  float wideGlow = exp(-max(d, 0.0) * 5.2);
  return color * (core * 1.25 + midGlow * 0.55 + wideGlow * 0.22);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Counter-clockwise corkscrew camera drift
  float zoom = 1.0 - uAudioBass * 0.11;
  vec2 p = uv * zoom;
  p *= rot2(-t * 0.16);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Mint to deep forest-emerald cyber space (high contrast for double-helix nodes)
  vec3 deepForest = vec3(0.004, 0.022, 0.015);
  vec3 cyberMint = vec3(0.05, 0.48, 0.30);
  vec3 coreMint = vec3(0.32, 1.22, 0.78);
  vec3 col = mix(cyberMint * 0.42, deepForest, smoothstep(0.06, 0.88, r));
  col += coreMint * exp(-r * 5.2) * (0.36 + uAudioBass * 0.28);

  float hiBoost = 1.0 + uAudioHigh * 0.80;
  vec3 emeraldHot = vec3(0.18, 1.56, 0.72);
  vec3 limeWhite = vec3(1.12, 1.62, 1.28);

  // Double-helix data dot streams spiraling through depth
  for (int i = 0; i < 16; i++) {
    float fi = float(i);
    float z = fract(t * 0.38 + fi / 16.0);
    float rad = mix(0.07, 1.02, z * z) * (1.0 + uAudioBass * 0.06);
    float angBase = z * 8.5 - t * 1.4;
    float fade = smoothstep(0.0, 0.12, z) * (1.0 - smoothstep(0.82, 1.0, z));

    // Strand A and Strand B (180 deg apart)
    vec2 nodeA = vec2(cos(angBase), sin(angBase)) * rad;
    vec2 nodeB = -nodeA;
    float dotR = mix(0.008, 0.036, z * z);

    float dDotA = length(p - nodeA) - dotR;
    float dDotB = length(p - nodeB) - dotR;

    // Subtle connecting data rung every 4th node
    float dRung = 1e5;
    if (mod(fi, 2.0) < 0.5) {
      float proj = clamp(dot(p - nodeA, nodeB - nodeA) / max(dot(nodeB - nodeA, nodeB - nodeA), 1e-4), 0.0, 1.0);
      dRung = length(p - mix(nodeA, nodeB, proj)) - dotR * 0.2;
    }

    float blink = 0.55 + 0.45 * sin(t * 6.0 + fi * 1.7);
    col += multiGlow(min(dDotA, dDotB), px * 1.8, limeWhite, hiBoost) * fade * blink * 0.72;
    col += multiGlow(dRung, px * 1.8, emeraldHot, hiBoost) * fade * 0.28;
  }

  // Minimal outer cyber-ring horizon ticks
  float dRing1 = abs(r - 0.52) - 0.003;
  float ticks = smoothstep(0.75, 0.96, abs(sin(a * 32.0 + t * 0.7)));
  col += emeraldHot * (1.0 - smoothstep(0.0, px * 2.0, dRing1)) * ticks * 0.45 * hiBoost;

  // Flying CROSSHAIR / PLUS shards with heavy foreground RGB chromatic aberration
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float rnd = hash21(vec2(fi, 33.17));
    float z = fract(t * (0.50 + 0.30 * rnd + uAudioBass * 0.22) + rnd);
    float ang = rnd * 6.2831 + sin(t * 0.6 + fi) * 0.22;
    float spread = mix(0.05, 0.94, z * z);
    vec2 pos = vec2(cos(ang), sin(ang)) * spread;

    float size = mix(0.016, 0.12, z * z) * (0.65 + 0.35 * uShardAmt);
    float thick = size * 0.22;
    vec2 sp = (p - pos) * rot2(t * (1.0 + rnd * 1.9) * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0));

    // Heavy foreground RGB split controlled by z*z and uChromaAmt
    float ca = (0.003 + z * z * 0.032) * uChromaAmt * (0.55 + uAudioHigh * 1.1);
    vec2 dir = normalize(p + vec2(0.0001));

    float dG = sdCross(sp, size, thick);
    float dR = sdCross(sp + dir * ca, size, thick);
    float dB = sdCross(sp - dir * ca, size, thick);

    float sFade = smoothstep(0.02, 0.18, z) * (1.0 - smoothstep(0.84, 1.0, z)) * step(0.1, uShardAmt);
    float cG = 1.0 - smoothstep(0.0, px * 1.8, dG);
    float cR = 1.0 - smoothstep(0.0, px * 1.8, dR);
    float cB = 1.0 - smoothstep(0.0, px * 1.8, dB);
    float halo = exp(-max(dG, 0.0) * 18.0) * 0.42;

    vec3 shardCol = vec3(cR * 1.45, cG * 1.55, cB * 1.45) * hiBoost + emeraldHot * halo;
    col += shardCol * sFade * 0.72 * min(uShardAmt, 1.2);
  }

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
