/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_006: Neo-Tokyo Torii Corridor Tunnel with 5-layer perspective crimson Torii gates, wet reflective obsidian floor, glowing golden lantern pillars, diagonal cyan rain streaks, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Glide Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uRainAmt", "LABEL": "Neon Rain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Torii Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

// Single Torii gate silhouette SDF centered at origin scaled by s
float sdTorii(vec2 p, float s) {
  vec2 q = p / max(s, 0.02);
  float topBeam = sdBox(q - vec2(0.0, 0.56 - 0.06 * q.x * q.x), vec2(0.84, 0.055));
  float subBeam = sdBox(q - vec2(0.0, 0.34), vec2(0.68, 0.042));
  float pillar = sdBox(vec2(abs(q.x) - 0.44, q.y + 0.06), vec2(0.052, 0.62));
  float strut = sdBox(q - vec2(0.0, 0.45), vec2(0.036, 0.08));
  return min(min(topBeam, subBeam), min(pillar, strut)) * s;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Gentle glide sway & bass zoom breath
  vec2 p = uv * (1.0 - uAudioBass * 0.08);
  p.x += sin(t * 0.42) * 0.045;

  // Dark wet night sky to obsidian floor gradient
  vec3 col = mix(vec3(0.028, 0.008, 0.018), vec3(0.006, 0.012, 0.028), smoothstep(-0.1, 0.55, p.y));
  vec3 vermilion = vec3(1.56, 0.16, 0.14);
  vec3 lanternGold = vec3(1.58, 1.06, 0.24);
  vec3 neonCyan = vec3(0.10, 1.18, 1.56);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Mirror wet reflection below horizon line (y < -0.18)
  float horizon = -0.18;
  bool isFloor = p.y < horizon;
  vec2 gp = p;
  if (isFloor) {
    gp.y = horizon + (horizon - p.y) + sin(p.x * 28.0 + t * 5.0) * 0.008;
  }

  // Soft cyan cyber mist at horizon center
  col += neonCyan * exp(-length(p - vec2(0.0, 0.04)) * 4.2) * (0.34 + uAudioBass * 0.22);

  // 5 perspective Torii gates advancing toward camera
  for (int i = 0; i < 5; i++) {
    float fi = float(i);
    float gz = fract(t * 0.42 + fi * 0.20);
    float scale = mix(0.08, 1.48, gz * gz);
    float dG = sdTorii(gp - vec2(0.0, horizon + 0.34 * scale), scale);
    float core = (1.0 - smoothstep(0.0, px * 1.8, dG)) * hiBoost;
    float glow = exp(-max(dG, 0.0) * 26.0);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.78, 1.0, gz));
    float refl = isFloor ? 0.55 : 1.0;
    col += vermilion * (core * 1.15 + glow * 0.46) * fade * refl;

    // Twin warm lantern lights flanking each gate base
    vec2 lp = vec2(abs(gp.x) - 0.56 * scale, gp.y - (horizon + 0.16 * scale));
    float dLan = length(lp) - 0.032 * scale;
    col += lanternGold * exp(-max(dLan, 0.0) * 28.0 / max(scale, 0.25)) * fade * refl * 0.72 * hiBoost;
  }

  // Subtle diagonal cyan rain streaks
  if (uRainAmt > 0.05) {
    vec2 rUv = (uv + vec2(uv.y * 0.25, t * 2.4)) * vec2(32.0, 4.5);
    vec2 rid = floor(rUv);
    vec2 rf = fract(rUv) - 0.5;
    float rrnd = hash21(rid);
    float streak = smoothstep(0.06, 0.0, abs(rf.x)) * smoothstep(0.42, 0.0, abs(rf.y)) * step(0.76, rrnd);
    col += neonCyan * streak * 0.45 * uRainAmt * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
