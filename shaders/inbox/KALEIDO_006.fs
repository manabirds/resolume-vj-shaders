/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KALEIDO_006: 6-Fold Stained-Glass Hexagonal Crystal Kaleidoscope with ornate lead-rimmed jewel cells, royal gold/crimson/emerald palette, strong S-curve sinusoidal radial swirl, cathedral rosette core, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "PRISM", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Mirror Fold", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 12.0 },
    { "NAME": "uSwirlAmt", "LABEL": "S-Swirl Power", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "uGlowGain", "LABEL": "Jewel Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

// Stained-glass hexagonal cell: returns (edgeDist, cellHash, innerDist)
vec3 hexCell(vec2 p) {
  vec2 s = vec2(1.0, 1.7320508);
  vec4 hC = floor(vec4(p, p - vec2(0.5, 1.0)) / s.xyxy) + 0.5;
  vec4 h = vec4(p - hC.xy * s, p - (hC.zw + 0.5) * s);
  bool pickA = dot(h.xy, h.xy) < dot(h.zw, h.zw);
  vec2 gv = pickA ? h.xy : h.zw;
  vec2 id = pickA ? hC.xy : hC.zw;
  vec2 q = abs(gv);
  float edge = 0.5 - max(dot(q, normalize(s)), q.x);
  return vec3(edge, hash21(id + 5.19), length(gv));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Slow majestic breathing & clockwise drift
  float zoom = 1.02 - uAudioBass * 0.16;
  uv *= zoom;
  uv *= rot2(t * 0.06);

  // 6-fold polar folding with STRONG S-curve sinusoidal warp
  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);
  float seg = (2.0 * PI) / max(uSymmetry, 4.0);
  a += sin(r * 5.8 - t * 0.85) * (uSwirlAmt + uAudioBass * 0.28)
     + cos(r * 2.6 + t * 0.55) * (uSwirlAmt * 0.35);
  a = abs(mod(a, seg) - seg * 0.5);

  vec2 kUv = vec2(cos(a), sin(a)) * r;

  // Deep velvet-obsidian base
  vec3 col = vec3(0.015, 0.006, 0.010);
  vec3 gold = vec3(1.52, 1.08, 0.22);
  vec3 crimson = vec3(1.42, 0.14, 0.28);
  vec3 emerald = vec3(0.10, 1.18, 0.58);

  // 2 layered stained-glass hexagonal crystal meshes
  for (int layer = 0; layer < 2; layer++) {
    float lf = float(layer);
    float scale = 4.6 + lf * 3.2;
    vec2 p = kUv * scale + vec2(-t * (0.28 + lf * 0.16), sin(t * 0.35 + lf) * 0.35);
    vec3 hx = hexCell(p);

    // Rich jewel color selected per hexagonal cell
    float toneSel = fract(hx.y * 3.0 + r * 0.4 - t * 0.08 + lf * 0.35);
    vec3 jewelCol = mix(crimson, emerald, smoothstep(0.28, 0.42, toneSel));
    jewelCol = mix(jewelCol, gold, smoothstep(0.68, 0.82, toneSel));

    // Heavy leaded stained-glass interior facet gradient + golden rim bevel
    float interior = smoothstep(0.055, 0.18, hx.x);
    float facetLight = 0.45 + 0.55 * (1.0 - smoothstep(0.0, 0.48, hx.z));
    float leadLine = 1.0 - smoothstep(0.0, px * scale * 2.0 + 0.032, hx.x);
    float goldBevel = exp(-abs(hx.x - 0.055) * 34.0);

    float hiSpark = 1.0 + uAudioHigh * (0.65 + 0.55 * hx.y);
    float weight = layer == 0 ? 0.72 : 0.38;
    float pulse = 0.72 + 0.28 * sin(t * 2.2 + hx.y * 6.2831);

    col += jewelCol * interior * facetLight * pulse * weight;
    col *= (1.0 - leadLine * (layer == 0 ? 0.65 : 0.25));
    col += gold * goldBevel * hiSpark * weight * 0.85;
  }

  // Ornate cathedral rosette center rings
  float roseWave = 0.045 * abs(sin(a * uSymmetry * 1.5 - t * 0.7));
  float dRose1 = abs(r - (0.19 + roseWave + uAudioBass * 0.03)) - 0.008;
  float dRose2 = abs(r - (0.095 + uAudioBass * 0.015)) - 0.006;
  float rGlow1 = (1.0 - smoothstep(0.0, px * 2.2, dRose1)) + exp(-max(dRose1, 0.0) * 18.0) * 0.6;
  float rGlow2 = (1.0 - smoothstep(0.0, px * 2.2, dRose2)) + exp(-max(dRose2, 0.0) * 20.0) * 0.55;
  col += (gold * rGlow1 + crimson * rGlow2 * 0.85) * (1.0 + uAudioHigh * 0.7) * 0.82;

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
