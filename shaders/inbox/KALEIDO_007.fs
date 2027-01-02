/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KALEIDO_007: Japanese Asanoha Gold-Leaf Kaleidoscope with 6-fold polar mirror folding, crisp hemp-leaf triangular lattice lines across 2 parallax planes, glowing sakura pearl nodes, imperial gold/sakura/indigo palette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "PRISM", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Mirror Fold", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uGlowGain", "LABEL": "Gold Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

// Crisp Asanoha-inspired starburst triangular lattice distance
float asanohaLattice(vec2 p, float scale) {
  vec2 q = p * scale;
  vec2 s = vec2(1.0, 1.7320508);
  vec2 a = mod(q, s) - s * 0.5;
  vec2 b = mod(q - s * 0.5, s) - s * 0.5;
  vec2 gv = dot(a, a) < dot(b, b) ? a : b;
  vec2 av = abs(gv);
  // 3-axis hex outline + internal starburst rays
  float dHexEdge = abs(0.5 - max(dot(av, normalize(s)), av.x));
  float dRay1 = abs(av.y);
  float dRay2 = abs(dot(av, vec2(0.8660254, -0.5)));
  return min(dHexEdge, min(dRay1, dRay2)) / scale;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float zoom = 1.0 - uAudioBass * 0.14;
  uv *= zoom;
  uv *= rot2(-t * 0.08);

  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);
  float seg = (2.0 * PI) / max(uSymmetry, 4.0);
  a += sin(r * 3.4 - t * 0.45) * 0.18;
  a = abs(mod(a, seg) - seg * 0.5);
  vec2 kUv = vec2(cos(a), sin(a)) * r;

  // Deep indigo lacquer base
  vec3 col = vec3(0.010, 0.008, 0.032);
  vec3 impGold = vec3(1.58, 1.18, 0.28);
  vec3 sakura = vec3(1.54, 0.44, 0.72);
  vec3 frost = vec3(1.50, 1.48, 1.56);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // 2 parallax layers of Asanoha gold-leaf lattices
  for (int layer = 0; layer < 2; layer++) {
    float lf = float(layer);
    float sc = 4.2 + lf * 3.4;
    vec2 p = kUv + vec2(-t * (0.09 + lf * 0.05), sin(t * 0.25 + lf) * 0.06);
    float dLat = asanohaLattice(p, sc) - (0.0025 - lf * 0.0008);
    float line = (1.0 - smoothstep(0.0, px * 1.6, dLat)) * hiBoost;
    float glow = exp(-max(dLat, 0.0) * 38.0);
    vec3 lCol = layer == 0 ? impGold : sakura;
    col += lCol * (line * 0.95 + glow * 0.42) * (layer == 0 ? 0.78 : 0.46);
  }

  // Sakura pearl nodes scattered in mirror space
  vec2 sp = kUv * 6.5 - vec2(t * 0.4, 0.0);
  vec2 cid = floor(sp);
  vec2 cf = fract(sp) - 0.5;
  float rnd = hash21(cid + 19.3);
  float dNode = length(cf) - (0.09 + 0.06 * rnd);
  float nGlow = smoothstep(0.04, -0.02, dNode) * step(0.55, rnd);
  col += mix(sakura, frost, fract(rnd * 4.1)) * nGlow * (0.65 + 0.35 * sin(t * 3.2 + rnd * 6.28)) * hiBoost * 0.65;

  // Central gold blossom aperture
  float dBlossom = abs(r - (0.15 + 0.05 * cos(a * uSymmetry) + uAudioBass * 0.03)) - 0.005;
  col += (impGold * (1.0 - smoothstep(0.0, px * 1.8, dBlossom)) + sakura * exp(-max(dBlossom, 0.0) * 28.0) * 0.65) * hiBoost * 0.9;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
