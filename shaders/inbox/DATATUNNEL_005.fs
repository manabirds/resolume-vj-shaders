/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DATATUNNEL_005: Astral Prism Glass Warp Tunnel with full-spectrum iridescent Cosine Palette atmosphere, curved hyperbolic warp arcs, spinning faceted pentagon glass panes with edge RGB split, dense star streaks, twist-zoom hyperspace motion, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATATUNNEL", "TUNNEL", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uShardAmt", "LABEL": "Glass Panes", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Prism Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

float sdPentagon(vec2 p, float r) {
  const vec3 k = vec3(0.809016994, 0.587785252, 0.726542528);
  p.x = abs(p.x);
  p -= 2.0 * min(dot(vec2(-k.x, k.y), p), 0.0) * vec2(-k.x, k.y);
  p -= 2.0 * min(dot(vec2(k.x, k.y), p), 0.0) * vec2(k.x, k.y);
  p -= vec2(clamp(p.x, -r * k.z, r * k.z), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  float r0 = max(length(uv), 0.005);
  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  p *= rot2(r0 * 0.28 + t * 0.12);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Iridescent nebula atmospheric base
  vec3 prismBg = cosPalette(a / (2.0 * PI) + r * 0.45 - t * 0.12, vec3(0.18, 0.12, 0.26), vec3(0.16, 0.14, 0.20), vec3(1.0), vec3(0.0, 0.33, 0.67));
  vec3 col = prismBg * smoothstep(0.95, 0.08, r);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // Dense prism star-streak warp lines
  float raySeg = floor((a + PI) / (2.0 * PI) * 84.0);
  float rrnd = hash21(vec2(raySeg, 17.3));
  float phase = fract(r * 2.3 - t * (1.9 + rrnd * 2.1 + uAudioBass * 0.8) + rrnd);
  float rMask = smoothstep(0.016, 0.0, abs(fract((a + PI) / (2.0 * PI) * 84.0) - 0.5) - 0.04);
  float rLen = smoothstep(0.24, 0.0, abs(phase - 0.5));
  vec3 streakCol = cosPalette(rrnd + t * 0.18, vec3(0.65), vec3(0.45), vec3(1.0), vec3(0.0, 0.33, 0.67));
  col += streakCol * rMask * rLen * step(0.28, rrnd) * smoothstep(0.05, 0.28, r) * 0.65 * hiBoost;

  // Curved hyperbolic prism warp arcs
  float arcWave = abs(sin(a * 3.0 + 1.4 / r - t * 2.4)) * r * 0.42;
  vec3 arcCol = cosPalette(r * 0.8 - t * 0.22, vec3(0.62), vec3(0.46), vec3(1.0), vec3(0.12, 0.45, 0.78));
  col += arcCol * exp(-arcWave * 28.0) * smoothstep(0.08, 0.26, r) * exp(-r * 0.85) * 0.48 * hiBoost;

  // Spinning faceted pentagon glass panes with matched RGB edge split
  for (int i = 0; i < 8; i++) {
    float fi = float(i);
    float rnd = hash21(vec2(fi, 41.2));
    float z = fract(t * (0.52 + 0.28 * rnd + uAudioBass * 0.22) + rnd);
    float ang = rnd * 6.2831 + sin(t * 0.4 + fi) * 0.25;
    vec2 pos = vec2(cos(ang), sin(ang)) * mix(0.04, 0.94, z * z);
    float size = mix(0.018, 0.115, z * z) * (0.65 + 0.35 * uShardAmt);
    vec2 sp = (p - pos) * rot2(t * (1.2 + rnd * 1.9));

    float ca = (0.002 + z * 0.016) * (0.55 + uAudioHigh * 0.95);
    vec2 dir = normalize(p + vec2(0.0001));
    float dG = abs(sdPentagon(sp, size)) - size * 0.10;
    float dR = abs(sdPentagon(sp + dir * ca, size)) - size * 0.10;
    float dB = abs(sdPentagon(sp - dir * ca, size)) - size * 0.10;

    float sFade = smoothstep(0.02, 0.18, z) * (1.0 - smoothstep(0.82, 1.0, z)) * step(0.1, uShardAmt);
    vec3 shardRGB = vec3(
      1.0 - smoothstep(0.0, px * 1.8, dR),
      1.0 - smoothstep(0.0, px * 1.8, dG),
      1.0 - smoothstep(0.0, px * 1.8, dB)
    );
    col += (shardRGB * 1.45 + arcCol * exp(-max(dG, 0.0) * 26.0) * 0.45) * sFade * hiBoost * 0.72;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
