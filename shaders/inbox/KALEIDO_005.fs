/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "KALEIDO_005: 12-Fold Ice Laser Kaleidoscope with elongated linear laser petals across 3 parallax shells, 4-point starburst dust sparkles, delicate Arctic-blue/violet/white palette, brisk counter-clockwise rotation, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["KALEIDO", "PRISM", "ABSTRACT", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flow Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uSymmetry", "LABEL": "Mirror Fold", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uGlowGain", "LABEL": "Laser Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

// Crisp segment SDF for razor-thin laser petals
float sdSegment(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a;
  vec2 ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  return length(pa - ba * h);
}

// 4-point star sparkle SDF
float sdStar4(vec2 p, float r) {
  p = abs(p);
  float d = (p.x * p.y) / max(r, 0.001) + max(p.x, p.y) * 0.25 - r * 0.16;
  return max(d, max(p.x, p.y) - r);
}

vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.5, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 26.0);
  float wideGlow = exp(-max(d, 0.0) * 6.5);
  return color * (core * 1.35 + midGlow * 0.55 + wideGlow * 0.20);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Brisk counter-clockwise rotation + bass breathing zoom
  float zoom = 1.0 - uAudioBass * 0.15;
  uv *= zoom;
  uv *= rot2(-t * 0.18);

  // 12-fold polar mirror folding with minimal gentle radial wave
  float r = max(length(uv), 0.0005);
  float a = atan(uv.y, uv.x);
  float seg = (2.0 * PI) / max(uSymmetry, 6.0);
  a += sin(r * 2.2 - t * 0.45) * 0.06;
  a = abs(mod(a, seg) - seg * 0.5);

  vec2 kUv = vec2(cos(a), sin(a)) * r;

  // Arctic midnight base
  vec3 col = vec3(0.005, 0.009, 0.026);
  vec3 iceBlue = vec3(0.24, 0.78, 1.58);
  vec3 violet = vec3(0.64, 0.30, 1.52);
  vec3 frostWhite = vec3(1.48, 1.55, 1.68);

  // 3 parallax layers of elongated linear laser petals
  for (int layer = 0; layer < 3; layer++) {
    float lf = float(layer);
    float radFlow = fract(r * (1.8 + lf * 0.55) - t * (0.42 + lf * 0.18 + uAudioBass * 0.22));
    float shellR = mix(0.06, 0.92, radFlow);
    float shellFade = smoothstep(0.0, 0.14, radFlow) * (1.0 - smoothstep(0.75, 1.0, radFlow));

    vec2 p = kUv - vec2(shellR, 0.0);
    p *= rot2(sin(t * 0.6 + lf * 2.1) * 0.18 + lf * 0.14);

    // Thin radial laser spoke pair + flanking V-rays
    float len = 0.09 + 0.06 * lf;
    float dMain = sdSegment(p, vec2(-len, 0.0), vec2(len * 1.15, 0.0)) - 0.002;
    float dSide = sdSegment(vec2(p.x, abs(p.y)), vec2(-len * 0.6, 0.012), vec2(len * 0.7, 0.045 + lf * 0.012)) - 0.0018;

    float hiBoost = 1.0 + uAudioHigh * (0.85 + 0.3 * lf);
    vec3 rayCol = layer == 0 ? frostWhite : (layer == 1 ? iceBlue : violet);
    col += multiGlow(min(dMain, dSide), px * 1.6, rayCol, hiBoost) * shellFade * exp(-lf * 0.22) * 0.68;
  }

  // Stardust 4-point sparkles scattered across polar field
  for (int s = 0; s < 2; s++) {
    float sf = float(s);
    float sc = 7.5 + sf * 5.0;
    vec2 sp = kUv * sc;
    sp.x -= t * (0.85 + sf * 0.5);
    vec2 cid = floor(sp);
    vec2 cf = fract(sp) - 0.5;
    float rnd = hash21(cid + sf * 31.7);
    vec2 off = vec2((rnd - 0.5) * 0.42, (fract(rnd * 9.3) - 0.5) * 0.42);
    float twinkle = 0.4 + 0.6 * sin(t * 6.5 + rnd * 12.56);
    float sRad = (0.08 + 0.11 * rnd) * (0.65 + 0.35 * twinkle);
    float dStar = sdStar4((cf - off) * rot2(rnd * 3.14), sRad);
    float show = step(0.55, rnd);
    vec3 sCol = mix(iceBlue, frostWhite, fract(rnd * 4.7));
    if (rnd > 0.85) sCol = mix(violet, frostWhite, 0.5);
    float hiSpark = 1.0 + uAudioHigh * 1.15;
    col += multiGlow(dStar, px * sc, sCol, hiSpark) * show * smoothstep(0.03, 0.2, r) * 0.48;
  }

  // Crisp double-star central aperture core
  float starR = 0.11 + 0.055 * cos(a * uSymmetry) + uAudioBass * 0.04;
  float dCore1 = abs(r - starR) - 0.0028;
  float dCore2 = abs(r - (starR * 0.62)) - 0.002;
  col += multiGlow(dCore1, px * 1.8, iceBlue, 1.0 + uAudioHigh * 0.9) * exp(-r * 2.2) * 0.85;
  col += multiGlow(dCore2, px * 1.8, frostWhite, 1.0 + uAudioHigh * 0.9) * exp(-r * 2.8) * 0.65;

  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
