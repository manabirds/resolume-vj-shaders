/*{
  "DESCRIPTION": "DONTOSAI_001 - Seasonal Japanese Winter Fire Festival (Dontosai / Sagicho / Dosojin, Jan 14-16) full-bleed v3 Layer 4 shader with high-contrast vermilion flame ribbons, rising molten-gold embers, and deep indigo winter-night aurora",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEASONAL", "DONTOSAI", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.6, "MAX": 2.6 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uEmberDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorFlame", "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.03, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.70, 0.12, 1.0] },
    { "NAME": "uColorNight", "TYPE": "color", "DEFAULT": [0.07, 0.16, 0.58, 1.0] }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.23);
  return fract(p.x * p.y);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  float a = hash21(i);
  float b = hash21(i + vec2(1.0, 0.0));
  float c = hash21(i + vec2(0.0, 1.0));
  float d = hash21(i + vec2(1.0, 1.0));
  return mix(mix(a, b, u.x), mix(c, d, u.x), u.y);
}

float fbm(vec2 p) {
  float val = 0.0;
  float amp = 0.5;
  mat2 rot = mat2(0.80, -0.60, 0.60, 0.80);
  for (int i = 0; i < 4; i++) {
    val += amp * vnoise(p);
    p = rot * p * 2.03 + vec2(3.1, 1.7);
    amp *= 0.5;
  }
  return val;
}

float emberLayer(vec2 uv, float t, float gridScale, float driftX, float riseY, float densityBoost) {
  vec2 g = uv * gridScale;
  g.y -= t * riseY;
  g.x += sin(uv.y * 2.8 + t * 0.95) * driftX;
  vec2 id = floor(g);
  vec2 cell = fract(g) - 0.5;
  float rnd = hash21(id + gridScale * 1.37);
  float thresh = clamp(0.86 - 0.14 * densityBoost, 0.52, 0.93);
  float mask = step(thresh, rnd);
  vec2 offset = (vec2(fract(rnd * 17.3), fract(rnd * 31.7)) - 0.5) * 0.36;
  offset.x += 0.06 * sin(t * (2.6 + rnd * 2.4) + rnd * 19.0);
  float dist = length(cell - offset);
  float flicker = 0.55 + 0.45 * sin(t * (5.2 + rnd * 6.0) + rnd * 43.0);
  float core = exp(-dist * 34.0);
  float halo = exp(-dist * 13.0) * 0.36;
  float cellFade = exp(-dist * dist * 16.0);
  return (core + halo) * cellFade * mask * flicker;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  vec2 fullUv = gl_FragCoord.xy / res;
  float t = TIME * uSpeed;
  float beat = 1.0 + 0.28 * uAudioLow;
  vec2 p = uv * uScale;

  // Motion 1: Continuous domain-warped bonfire flame curtains across full 16:9 width
  vec2 warp = vec2(
    fbm(vec2(p.x * 1.45, p.y * 1.05 - t * 0.98)),
    fbm(vec2(p.x * 1.25 + 4.7, p.y * 1.20 - t * 1.22))
  );
  float fA = fbm(vec2(p.x * 1.95 + warp.x * 1.55, p.y * 1.35 - t * 1.42));
  float fB = fbm(vec2(p.x * 2.75 - warp.y * 1.25, p.y * 1.95 - t * 1.95 + 2.4));

  // Dramatic vertical bonfire contrast: blazing lower flames tapering into crisp indigo sky
  float baseRise = exp(-max(fullUv.y - 0.04, 0.0) * 2.15);
  float ribbon = exp(-abs(fA - 0.52) * 14.5) * (0.28 + 1.05 * baseRise);
  float tongue = exp(-abs(fB - 0.55) * 19.0) * (0.22 + 1.15 * baseRise);
  float filament = exp(-abs(fA - fB) * 22.0) * (0.18 + 0.85 * baseRise);

  // Sacred bamboo/shimenawa diagonal heat-haze light beams sweeping across the full frame
  float beamPhase = p.x * 4.4 + sin(p.y * 2.4 - t * 0.85) * 1.25 - t * 0.62;
  float beam = exp(-abs(sin(beamPhase)) * 12.0) * (0.14 + 0.34 * baseRise);
  float crossBeam = exp(-abs(sin(p.x * 2.9 - p.y * 1.4 + t * 0.48)) * 15.0) * 0.14;

  // Deep winter night indigo sky with subtle drifting aurora bands extending to screen edges
  float skyWave = 0.25 + 0.75 * (0.5 + 0.5 * sin(p.x * 2.1 + warp.x * 2.5 - t * 0.35));
  float upperFrost = 0.32 + 0.68 * smoothstep(0.18, 0.96, fullUv.y);
  vec3 col = uColorNight.rgb * (0.14 + 0.28 * skyWave * upperFrost);

  // Saturated crimson/vermilion flame body + sharp molten-gold crest ridges
  col += uColorFlame.rgb * (ribbon * 0.92 + beam * 0.85 + crossBeam * 0.70) * beat;
  vec3 ridgeCol = mix(uColorFlame.rgb, uColorGold.rgb, 0.72);
  col += ridgeCol * (tongue * 0.78 + filament * 0.85) * (0.85 + 0.38 * uAudioLow);

  // Blazing horizon ember bed reaching full 16:9 left/right edges
  float horizonGlow = exp(-abs(fullUv.y - 0.03) * 6.8) * (0.55 + 0.42 * sin(p.x * 3.1 + t * 1.25));
  col += mix(uColorFlame.rgb, uColorGold.rgb, 0.32) * max(horizonGlow, 0.0) * 0.68;

  // Motion 2: Two independent rising ember spark layers + cool twinkling frost motes
  float eNear = emberLayer(p, t, 8.0, 0.36, 1.48, uEmberDensity);
  float eFar = emberLayer(p + vec2(3.1, 1.7), t * 0.82, 14.0, 0.24, 0.95, uEmberDensity);
  vec3 emberTint = mix(uColorGold.rgb, vec3(1.0, 0.94, 0.78), 0.35);
  col += emberTint * (eNear * 1.55 + eFar * 1.05) * (0.85 + 0.65 * uAudioHigh);

  float frost = emberLayer(p * 1.15 - vec2(1.9, 2.3), t * 0.20, 18.0, 0.05, -0.18, 0.72);
  col += mix(vec3(0.62, 0.84, 1.0), uColorNight.rgb, 0.20) * frost * upperFrost * (0.85 + 0.55 * uAudioHigh);

  // Final v3 exposure & exponential shoulder roll-off, full-frame edges bright
  col *= uGlow * (0.90 + 0.28 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}
