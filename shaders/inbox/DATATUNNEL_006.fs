/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "DATATUNNEL_006: Architectural Blueprint Data Tunnel with crisp deep blueprint-navy/pure-white technical drafting grid, protractor concentric measurement rings, dashed leader lines, floating wireframe square & L-bracket shards, razor-sharp clarity, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATATUNNEL", "TUNNEL", "HUD", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uShardAmt", "LABEL": "Bracket Density", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Drafting Gain", "TYPE": "float", "DEFAULT": 1.22, "MIN": 0.3, "MAX": 2.5 },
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

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.09);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Clean architectural blueprint-navy base
  vec3 col = mix(vec3(0.025, 0.075, 0.165), vec3(0.012, 0.042, 0.105), smoothstep(0.05, 0.95, r));
  vec3 draftWhite = vec3(1.42, 1.48, 1.56);
  vec3 draftBlue = vec3(0.42, 0.78, 1.28);
  float hiBoost = 1.0 + uAudioHigh * 0.65;

  // Fine background millimeter drafting grid
  vec2 gridUv = p * 12.0;
  vec2 gf = abs(fract(gridUv) - 0.5);
  float fineGrid = 1.0 - smoothstep(0.0, 0.04, min(gf.x, gf.y));
  vec2 majorUv = p * 3.0;
  vec2 mf = abs(fract(majorUv) - 0.5);
  float majorGrid = 1.0 - smoothstep(0.0, 0.025, min(mf.x, mf.y));
  col += draftBlue * (fineGrid * 0.10 + majorGrid * 0.24);

  // Dashed crosshair leader axes
  float dash = step(0.45, fract(max(abs(p.x), abs(p.y)) * 14.0 - t * 1.2));
  float dAxis = min(abs(p.x), abs(p.y)) - 0.0022;
  col += draftWhite * (1.0 - smoothstep(0.0, px * 1.6, dAxis)) * dash * 0.58;

  // 4 protractor concentric measurement rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float gz = fract(t * 0.28 + fi * 0.25);
    float rad = mix(0.08, 1.08, gz * gz) * (1.0 + uAudioBass * 0.04);
    float dRing = abs(r - rad) - 0.003;
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.78, 1.0, gz));
    float ticks = smoothstep(0.84, 0.98, abs(sin((a + t * 0.15 * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0)) * 36.0)));
    col += draftWhite * (1.0 - smoothstep(0.0, px * 1.6, dRing)) * fade * 0.72 * hiBoost;
    col += draftBlue * (1.0 - smoothstep(0.0, px * 1.8, abs(r - (rad + 0.018)) - 0.010)) * ticks * fade * 0.65;
  }

  // Floating wireframe square & L-bracket drafting shards
  for (int i = 0; i < 10; i++) {
    float fi = float(i);
    float rnd = hash21(vec2(fi, 29.7));
    float z = fract(t * (0.40 + 0.22 * rnd + uAudioBass * 0.16) + rnd);
    float ang = rnd * 6.2831;
    vec2 pos = vec2(cos(ang), sin(ang)) * mix(0.05, 0.92, z * z);
    float sz = mix(0.018, 0.105, z * z) * (0.65 + 0.35 * uShardAmt);
    vec2 sp = (p - pos) * rot2(mod(fi, 2.0) < 0.5 ? t * 0.45 : 0.0);

    float dObj = mod(fi, 2.0) < 0.5
      ? abs(sdBox(sp, vec2(sz, sz))) - 0.0035
      : min(sdBox(sp - vec2(sz * 0.5, 0.0), vec2(sz * 0.5, 0.0035)),
            sdBox(sp - vec2(0.0, sz * 0.5), vec2(0.0035, sz * 0.5)));
    float sFade = smoothstep(0.02, 0.18, z) * (1.0 - smoothstep(0.84, 1.0, z)) * step(0.1, uShardAmt);
    col += draftWhite * (1.0 - smoothstep(0.0, px * 1.6, dObj)) * sFade * 0.88 * hiBoost;
  }

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
