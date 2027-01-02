/*{
  "DESCRIPTION": "LUMINARIE_001 - Seasonal Kobe Luminarie Winter Illumination (Jan 29 - Feb 7, 2027) v3 full-bleed Layer 4 shader with high-contrast perspective baroque light-arch corridor, chasing LED festoon bulbs, and deep midnight cobalt night sky",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEASONAL", "LUMINARIE", "ILLUMINATION", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.12, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.72, 0.16, 1.0] },
    { "NAME": "uColorAccent", "TYPE": "color", "DEFAULT": [1.0, 0.12, 0.36, 1.0] },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.08, 0.74, 1.0, 1.0] }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

// Single baroque illuminated arch SDF (rounded crown + vertical side pillars)
float sdArch(vec2 p, float halfW, float baseH, float crownR) {
  vec2 q = vec2(abs(p.x), p.y);
  float dyPillar = max(abs(q.y - (baseH * 0.5 - 0.22)) - (baseH * 0.5 + 0.22), 0.0);
  float dPillar = length(vec2(q.x - halfW, dyPillar));
  float dCrown = abs(length(vec2(q.x, max(q.y - baseH, 0.0))) - crownR);
  float crownMask = step(baseH, q.y);
  return mix(dPillar, dCrown, crownMask);
}

// Chasing LED bulbs distributed evenly along an arch perimeter
float archBulbs(vec2 p, float halfW, float baseH, float crownR, float t, float layerIdx, float bulbCount) {
  vec2 q = vec2(abs(p.x), p.y);
  float ang = atan(max(q.y - baseH, 0.0), q.x);
  float isCrown = step(baseH, q.y);
  float archParam = mix((q.y + 0.42) * 2.4, 2.0 + (1.0 - ang / (PI * 0.5)) * 2.0, isCrown);
  float bulbPhase = fract(archParam * bulbCount * 0.25);
  float cellDist = abs(bulbPhase - 0.5);
  float dLine = sdArch(p, halfW, baseH, crownR);
  float dBulb = length(vec2(dLine * 18.0, cellDist * 2.4));
  float chase = 0.52 + 0.48 * sin(t * 4.2 - archParam * 3.1 + layerIdx * 1.7);
  return exp(-dBulb * 9.5) * chase;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y) * uScale;
  vec2 fullUv = gl_FragCoord.xy / res;
  float t = TIME * uSpeed;
  float beat = 1.0 + 0.24 * uAudioLow;

  // Deep midnight cobalt winter sky (high contrast so arches blaze vividly)
  float horizonBand = exp(-abs(fullUv.y - 0.42) * 4.5);
  vec3 col = vec3(0.010, 0.018, 0.075) + uColorCyan.rgb * (0.045 * horizonBand);

  // Subtle saturated side avenue wash keeping 16:9 edges rich and non-flat
  float sideWash = 0.04 + 0.09 * abs(uv.x);
  col += mix(uColorGold.rgb, uColorAccent.rgb, 0.5 + 0.5 * sin(t * 0.55)) * sideWash * 0.16;

  // Crisp winter night starfield in the upper open sky
  vec2 sg = uv * 17.0 + vec2(0.0, t * 0.04);
  vec2 sid = floor(sg);
  vec2 sf = fract(sg) - 0.5;
  float sr = hash21(sid);
  float starMask = step(0.86, sr);
  vec2 spos = (vec2(fract(sr * 13.7), fract(sr * 29.3)) - 0.5) * 0.34;
  float sd = length(sf - spos);
  float twinkle = 0.52 + 0.48 * sin(t * 3.8 + sr * 37.0);
  col += mix(vec3(0.86, 0.94, 1.0), uColorGold.rgb, 0.35) * exp(-sd * 36.0) * exp(-sd * sd * 18.0) * starMask * twinkle * (0.85 + 0.55 * uAudioHigh);

  // Motion 1: Infinite forward dolly through 6 illuminated baroque arch portals
  vec2 pArch = vec2(uv.x, uv.y + 0.12);
  for (int i = 0; i < 6; i++) {
    float fi = float(i);
    float z = fract(fi / 6.0 - t * 0.24);
    float persp = 0.28 + 1.48 * z * z;
    float fade = smoothstep(0.02, 0.25, z) * (1.0 - smoothstep(0.86, 1.0, z));

    vec2 q = pArch / persp;
    float halfW = 0.58;
    float baseH = 0.16;
    float crownR = 0.58;

    float dMain = sdArch(q, halfW, baseH, crownR);
    float dInner = sdArch(q, halfW * 0.84, baseH, crownR * 0.84);
    float dOuter = sdArch(q, halfW * 1.12, baseH, crownR * 1.12);

    float mainLine = exp(-dMain * 54.0) * 0.98 + exp(-dMain * 18.0) * 0.22;
    float innerLine = exp(-dInner * 58.0) * 0.62;
    float outerLine = exp(-dOuter * 60.0) * 0.50;

    // Motion 2: Travelling LED festoon bulbs chasing around each portal
    float bulbs = archBulbs(q, halfW, baseH, crownR, t, fi, 18.0);
    float bulbsInner = archBulbs(q, halfW * 0.84, baseH, crownR * 0.84, -t * 1.15, fi + 2.1, 14.0);

    // Ornate radial rosette filigree rays crowning each arch
    vec2 cPos = vec2(q.x, q.y - baseH);
    float cR = length(cPos);
    float cA = atan(cPos.y, cPos.x);
    float filigree = exp(-abs(sin(cA * 12.0 + t * 0.35 + fi * 0.6)) * 18.0)
                   * exp(-abs(cR - crownR * 0.98) * 18.0)
                   * step(baseH, q.y);

    float paletteMix = 0.5 + 0.5 * sin(fi * 1.25 + t * 0.45);
    vec3 archCol = mix(uColorGold.rgb, uColorAccent.rgb, paletteMix * 0.62);
    vec3 trimCol = mix(uColorCyan.rgb, uColorGold.rgb, 0.35 + 0.30 * sin(t * 0.8 - fi));

    vec3 layerCol = archCol * mainLine * 0.85
                  + trimCol * (innerLine + outerLine) * 0.60
                  + mix(uColorGold.rgb, vec3(1.0, 0.95, 0.78), 0.36) * (bulbs * 1.35 + bulbsInner * 0.82) * (0.85 + 0.55 * uAudioHigh)
                  + archCol * filigree * 0.65;

    col += layerCol * fade * beat * 0.84;
  }

  // Crisp golden vanishing-point rosette star deep down the arcade
  vec2 vp = vec2(uv.x, uv.y + 0.08);
  float vpR = length(vp);
  float vpA = atan(vp.y, vp.x);
  float rays = pow(0.5 + 0.5 * cos(vpA * 12.0 - t * 0.55), 14.0);
  col += uColorGold.rgb * rays * exp(-vpR * 5.8) * (0.55 + 0.45 * uAudioLow);
  col += mix(uColorGold.rgb, vec3(1.0, 0.96, 0.86), 0.42) * exp(-vpR * 10.5) * 0.58;

  // Wet stone promenade subtle reflection shimmer across lower 16:9 frame
  float floorMask = (1.0 - smoothstep(0.02, 0.40, fullUv.y));
  float shimmer = 0.5 + 0.5 * sin(uv.x * 20.0 + sin(uv.y * 42.0 - t * 2.4) * 1.5);
  col += mix(uColorGold.rgb, uColorCyan.rgb, 0.42) * floorMask * shimmer * 0.09 * (0.8 + 0.4 * uAudioHigh);

  // Final v3 exposure & exponential shoulder roll-off, full-frame edges bright
  col *= uGlow * (0.90 + 0.24 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}
