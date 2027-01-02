/*{
  "DESCRIPTION": "HYOBAKU_001 - Seasonal Sounkyo Onsen Icefall Festival (Jan 23 - Mar 7, 2027) v3 full-bleed Layer 4 background shader featuring high-contrast illuminated glacial icefall columns, deep sapphire night sky, violet-cyan-emerald spotlight beams, and drifting diamond-dust crystals edge-to-edge",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEASONAL", "HYOBAKU", "ICE", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uIceDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorIce", "TYPE": "color", "DEFAULT": [0.10, 0.82, 1.0, 1.0] },
    { "NAME": "uColorSpotA", "TYPE": "color", "DEFAULT": [0.82, 0.14, 1.0, 1.0] },
    { "NAME": "uColorSpotB", "TYPE": "color", "DEFAULT": [0.08, 0.98, 0.68, 1.0] }
  ]
}*/

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x),
    u.y
  );
}

// High-contrast parallax layer of sculpted vertical icefall columns & hanging stalactites
vec3 iceCurtain(vec2 uv, float t, float freq, float layerSeed, float alphaWeight, float audioLow, float audioHigh, vec3 iceCol, vec3 spotA, vec3 spotB) {
  float xScaled = uv.x * freq + layerSeed * 3.7;
  float colId = floor(xScaled);
  float localX = fract(xScaled) - 0.5;
  float rnd = hash11(colId * 17.3 + layerSeed * 41.1);

  // Sparse organic spacing so deep sapphire night sky breathes between ice spires
  float ridge = 0.06 * sin(uv.y * (11.0 + rnd * 9.0) + rnd * 15.0 + t * 0.45);
  float baseWidth = 0.09 + 0.09 * rnd + ridge * 0.18;
  float taper = 0.68 + 0.42 * smoothstep(-0.65, 0.65, uv.y);
  float halfW = baseWidth * taper;

  // Ice column surface distance and razor-sharp crystal rim edge
  float dCol = abs(localX) - halfW;
  float inside = 1.0 - smoothstep(-0.025, 0.03, dCol);
  float rim = exp(-abs(dCol) * 58.0);
  float rimHalo = exp(-abs(dCol) * 18.0) * 0.18;

  // Internal vertical frost striations & crisp refraction caustics
  float stria = 0.5 + 0.5 * sin((localX * 34.0) + vnoise(vec2(colId * 2.1, uv.y * 6.0 - t * 0.30)) * 4.2);
  float caustic = pow(max(stria, 0.0), 4.0) * inside;

  // Dramatic festival uplighting rising from the snowy river canyon base
  float uplight = exp(-max(uv.y + 0.54, 0.0) * 2.75);
  float midLift = exp(-max(abs(uv.y + 0.05), 0.0) * 2.6) * 0.25;

  // Saturated cycling LED spotlight wash per ice tower
  float spotPhase = 0.5 + 0.5 * sin(t * (0.42 + 0.25 * rnd) + colId * 1.37 + layerSeed);
  vec3 towerCol = mix(iceCol, mix(spotA, spotB, spotPhase), 0.46 + 0.28 * uplight);

  // Subtle hanging crystalline icicle teeth along upper ridge
  float icicleFreq = abs(sin((uv.x * freq * 2.0 + rnd * 5.0) * 3.14159));
  float icicleTip = 0.50 - 0.28 * icicleFreq * (0.55 + 0.45 * hash11(colId + 5.9));
  float dIcicle = max(uv.y - icicleTip, 0.0);
  float icicleGlow = exp(-abs(uv.y - icicleTip) * 52.0) * (1.0 - smoothstep(0.0, 0.12, dIcicle)) * 0.38;

  float body = inside * (0.07 + 0.38 * uplight + 0.12 * midLift) * (0.85 + 0.30 * audioLow);
  float edgeFlash = (rim + rimHalo) * (0.42 + 0.65 * uplight) * (0.88 + 0.45 * audioHigh);
  float refract = caustic * (0.34 + 0.58 * uplight) * (0.85 + 0.52 * audioHigh);

  return (towerCol * (body + refract) + mix(towerCol, vec3(0.92, 0.98, 1.0), 0.52) * (edgeFlash + icicleGlow * (0.75 + 0.45 * audioHigh))) * alphaWeight;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y) * uScale;
  vec2 fullUv = gl_FragCoord.xy / res;
  float t = TIME * uSpeed;
  float beat = 1.0 + 0.24 * uAudioLow;

  // Deep arctic midnight cobalt sky for dramatic festival illumination contrast
  float baseMist = exp(-abs(fullUv.y - 0.12) * 4.4);
  vec3 col = vec3(0.008, 0.016, 0.062)
           + uColorIce.rgb * (0.095 * baseMist)
           + mix(uColorSpotA.rgb, uColorSpotB.rgb, 0.5 + 0.5 * sin(uv.x * 1.4 + t * 0.35)) * (0.065 * baseMist);

  // Subtle flowing ice-fog noise across full 16:9 canvas
  float n1 = vnoise(vec2(uv.x * 2.4 + t * 0.12, uv.y * 1.8 - t * 0.08));
  float n2 = vnoise(vec2(uv.x * 4.8 - t * 0.18, uv.y * 3.2 + t * 0.10));
  float mistWave = (n1 * 0.6 + n2 * 0.4) * exp(-max(fullUv.y - 0.18, 0.0) * 1.8);
  col += mix(uColorIce.rgb, uColorSpotA.rgb, n2) * mistWave * 0.12 * (0.85 + 0.35 * uAudioLow);

  // 3 depth layers of towering illuminated icefall columns spanning full 16:9 width
  float dFar = 5.2 + 1.4 * uIceDensity;
  float dMid = 3.5 + 1.1 * uIceDensity;
  float dNear = 2.4 + 0.7 * uIceDensity;

  col += iceCurtain(uv + vec2(0.08 * sin(t * 0.20), 0.06), t * 0.72, dFar, 1.0, 0.44, uAudioLow, uAudioHigh, uColorIce.rgb, uColorSpotA.rgb, uColorSpotB.rgb);
  col += iceCurtain(uv + vec2(-0.06 * sin(t * 0.26), -0.02), t * 0.94, dMid, 4.3, 0.74, uAudioLow, uAudioHigh, uColorIce.rgb, uColorSpotA.rgb, uColorSpotB.rgb);
  col += iceCurtain(uv + vec2(0.11 * sin(t * 0.18 + 1.4), -0.08), t * 1.15, dNear, 8.7, 0.62, uAudioLow, uAudioHigh, uColorIce.rgb, uColorSpotA.rgb, uColorSpotB.rgb);

  // Sweeping festival spotlight beams rising from behind the gorge
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float beamX = -0.62 + fi * 0.62 + 0.20 * sin(t * (0.48 + fi * 0.16) + fi * 2.1);
    float tilt = 0.26 * sin(t * 0.35 + fi * 1.9);
    float dBeam = abs((uv.x - beamX) - (uv.y + 0.55) * tilt);
    float beam = exp(-dBeam * 14.5) * exp(-max(uv.y + 0.56, 0.0) * 1.45);
    vec3 bCol = i == 0 ? uColorIce.rgb : (i == 1 ? uColorSpotA.rgb : uColorSpotB.rgb);
    col += bCol * beam * (0.24 + 0.20 * uAudioLow) * beat;
  }

  // Crisp falling diamond-dust ice crystals across the entire frame
  vec2 dg = uv * 13.0 + vec2(sin(t * 0.3) * 0.4, t * 0.58);
  vec2 did = floor(dg);
  vec2 df = fract(dg) - 0.5;
  float dr = hash21(did);
  float dmask = step(clamp(0.84 - 0.08 * uIceDensity, 0.62, 0.92), dr);
  vec2 doff = (vec2(fract(dr * 19.7), fract(dr * 37.3)) - 0.5) * 0.30;
  float dd = length(df - doff);
  float twinkle = 0.45 + 0.55 * sin(t * (5.2 + dr * 5.5) + dr * 29.0);
  float dust = (exp(-dd * 40.0) + exp(-dd * 16.0) * 0.20) * exp(-dd * dd * 20.0) * dmask * twinkle;
  col += mix(vec3(0.90, 0.98, 1.0), uColorIce.rgb, 0.32) * dust * (0.90 + 0.72 * uAudioHigh);

  // Subtle icy river reflection shimmer band along the bottom edge
  float iceFloor = exp(-abs(fullUv.y - 0.05) * 18.0) * (0.55 + 0.45 * sin(uv.x * 18.0 - t * 1.8));
  col += mix(uColorIce.rgb, uColorSpotB.rgb, 0.35) * iceFloor * 0.38;

  // v3 exponential shoulder roll-off, opaque full-frame Layer 4 output
  col *= uGlow * (0.94 + 0.18 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  gl_FragColor = vec4(finalCol, 1.0);
}
