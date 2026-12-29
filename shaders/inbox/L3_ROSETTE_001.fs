/*{
  "DESCRIPTION": "L3_ROSETTE_001 - High-density Gothic stained-glass rose window v3 with multi-layer counter-rotation and flowing backlit caustic waves",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ROSETTE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.8 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 24.0 },
    { "NAME": "uGlassGlow", "TYPE": "float", "DEFAULT": 1.48, "MIN": 0.4, "MAX": 2.4 },
    { "NAME": "uLeadScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "uWaveSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.04, 0.76, 1.0, 1.0] },
    { "NAME": "uColorViolet", "TYPE": "color", "DEFAULT": [0.58, 0.22, 1.0, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.76, 0.26, 1.0] }
  ]
}*/

const float PI = 3.14159265359;
const float TAU = 6.28318530718;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 19.19);
  return fract(p.x * p.y);
}

float vnoise(vec2 p) {
  vec2 i = floor(p);
  vec2 f = fract(p);
  vec2 u = f * f * (3.0 - 2.0 * f);
  return mix(
    mix(hash21(i + vec2(0.0, 0.0)), hash21(i + vec2(1.0, 0.0)), u.x),
    mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x),
    u.y
  );
}

float glassTexture(vec2 p) {
  float n = 0.0;
  n += 0.52 * vnoise(p * 14.0);
  n += 0.30 * vnoise(p * 32.0 + 3.7);
  n += 0.18 * vnoise(p * 74.0 - 1.3);
  return n;
}

float sdCircle(vec2 p, float rad) {
  return length(p) - rad;
}

float sdLancet(vec2 p, float rInner, float rOuter, float halfW) {
  float midR = 0.5 * (rInner + rOuter);
  float span = max(rOuter - rInner, 0.05);
  float x = (p.x - midR) / (0.5 * span);
  float t = clamp((x + 1.0) * 0.5, 0.0, 1.0);
  float widthProfile = halfW * pow(max(1.0 - t * t, 0.0), 0.72) * (0.64 + 0.36 * smoothstep(0.0, 0.42, t));
  float dy = abs(p.y) - widthProfile;
  float dx = abs(p.x - midR) - 0.5 * span;
  return max(dy, dx);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = 2.04 * (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float r = length(uv);
  float t = TIME * uSpeed;
  float wt = TIME * uWaveSpeed;
  float aBase = atan(uv.y, uv.x);

  // Multi-layer counter-rotation (clockwork cathedral energy)
  float aInner  = aBase + t * 0.65;
  float aMain   = aBase - t * 0.34;
  float aOculus = aBase + t * 0.46;

  float petals = floor(uPetals + 0.5);
  float sector = TAU / max(petals, 4.0);

  // Main lancet sector coords
  float shiftedMain = mod(aMain + sector * 0.5, TAU);
  float localMain = mod(shiftedMain, sector) - sector * 0.5;
  float idxMain = floor(shiftedMain / sector);
  float halfMain = mod(aMain, sector) - sector * 0.5;
  vec2 pSec = vec2(cos(localMain), sin(localMain)) * r;
  vec2 pHalf = vec2(cos(halfMain), sin(halfMain)) * r;

  // Counter-rotating outer medallion sector coords
  float shiftedOc = mod(aOculus + sector * 0.5, TAU);
  float localOc = mod(shiftedOc, sector) - sector * 0.5;
  float idxOc = floor(shiftedOc / sector);
  vec2 pOcSec = vec2(cos(localOc), sin(localOc)) * r;

  // Fixed architectural aperture (no clunky uCenterGap knob)
  float rGap = 0.235;
  float rRing1 = rGap + 0.052;
  float rLancetStart = rRing1 + 0.016;
  float rLancetEnd = 0.745;
  float rOculus = 0.805;
  float rOuter = 0.915;

  float leadW = 0.0085 * uLeadScale;
  float goldW = 0.0052 * uLeadScale;

  // Flowing internal backlit cathedral caustic waves + radial pulse
  float tex = glassTexture(uv * 0.85 + vec2(0.06 * sin(wt * 0.45), 0.06 * cos(wt * 0.38)));
  float sweepBeam = pow(max(0.5 + 0.5 * cos(aBase * 3.0 - wt * 1.9), 0.0), 3.0);
  float radialPulse = 0.76 + 0.38 * sin(r * 16.0 - wt * 3.6 + uAudioLow * 1.5);
  float shimmer = (0.68 + 0.32 * sin(idxMain * 2.1 - wt * 2.0 + r * 8.0)) * radialPulse + 0.38 * sweepBeam;
  float caustic = 0.82 + 0.32 * sin(aMain * 5.0 - wt * 1.4 + tex * 4.2);

  vec3 col = vec3(0.0);
  float totalMask = 0.0;

  // Deep jewel base glass backing
  float inMainGlass = smoothstep(rGap, rGap + 0.008, r) * (1.0 - smoothstep(rOuter - 0.008, rOuter + 0.004, r));
  vec3 bgGlass = mix(uColorCyan.rgb * 0.28, uColorViolet.rgb * 0.34, 0.5 + 0.5 * sin(idxMain * 1.5 + r * 6.0 - wt));
  bgGlass *= (0.65 + 0.65 * tex) * shimmer * uGlassGlow;
  col += bgGlass * inMainGlass;
  totalMask = max(totalMask, inMainGlass);

  // 1. INNER SEGMENTED CYAN JEWEL RING (clockwise)
  float innerBand = smoothstep(rGap, rGap + 0.005, r) * (1.0 - smoothstep(rRing1 - 0.005, rRing1 + 0.005, r));
  float innerSpoke = abs(sin(aInner * petals)) * r;
  float innerLead = (1.0 - smoothstep(0.0, leadW * 1.0, abs(r - rGap)))
                  + (1.0 - smoothstep(0.0, leadW * 0.85, abs(r - rRing1)))
                  + (1.0 - smoothstep(0.0, leadW * 0.55, innerSpoke)) * innerBand;
  vec3 innerCol = mix(uColorCyan.rgb, vec3(0.86, 0.98, 1.0), 0.36) * (0.75 + 0.55 * tex) * (0.85 + 0.45 * sweepBeam + 0.35 * uAudioLow) * uGlassGlow;
  col = mix(col, innerCol, innerBand * (1.0 - clamp(innerLead, 0.0, 1.0)));
  col *= (1.0 - clamp(innerLead * 0.92, 0.0, 1.0) * innerBand);
  col += uColorGold.rgb * (1.0 - smoothstep(0.0, goldW * 1.5, abs(r - rGap))) * 1.45;
  col += uColorGold.rgb * (1.0 - smoothstep(0.0, goldW * 1.2, abs(r - rRing1))) * 1.05;

  // 2. PRIMARY GOTHIC LANCET ARCHES (counter-clockwise)
  float halfChord = rLancetEnd * sin(sector * 0.46) * 0.92;
  float dLancet = sdLancet(pSec, rLancetStart, rLancetEnd, halfChord);
  float inLancet = 1.0 - smoothstep(-0.003, 0.003, dLancet);

  float dInnerPetal = sdLancet(pSec, rLancetStart + 0.035, rLancetStart + 0.25, halfChord * 0.52);
  float inInnerPetal = (1.0 - smoothstep(-0.003, 0.003, dInnerPetal)) * inLancet;

  float dCrown = sdCircle(pSec - vec2(rLancetEnd - 0.145, 0.0), halfChord * 0.40);
  float inCrown = (1.0 - smoothstep(-0.003, 0.003, dCrown)) * inLancet;

  float spine = abs(pSec.y);
  float archRib = abs(abs(pSec.y) - halfChord * 0.46 * sin(clamp((pSec.x - rLancetStart) / 0.42, 0.0, 1.0) * PI));
  float midCross = abs(pSec.x - (rLancetStart + 0.23));
  float upCross = abs(pSec.x - (rLancetStart + 0.34));

  float lancetLead = (1.0 - smoothstep(0.0, leadW * 1.05, abs(dLancet)))
                   + (1.0 - smoothstep(0.0, leadW * 0.78, abs(dInnerPetal))) * inLancet
                   + (1.0 - smoothstep(0.0, leadW * 0.72, abs(dCrown))) * inLancet
                   + (1.0 - smoothstep(0.0, leadW * 0.48, spine)) * inLancet
                   + (1.0 - smoothstep(0.0, leadW * 0.45, archRib)) * inLancet
                   + (1.0 - smoothstep(0.0, leadW * 0.44, midCross)) * inLancet
                   + (1.0 - smoothstep(0.0, leadW * 0.42, upCross)) * inLancet;
  float lancetGold = (1.0 - smoothstep(leadW * 0.65, leadW * 0.65 + goldW, abs(dLancet)))
                   + (1.0 - smoothstep(leadW * 0.40, leadW * 0.40 + goldW, abs(dInnerPetal))) * inLancet
                   + (1.0 - smoothstep(leadW * 0.40, leadW * 0.40 + goldW, abs(dCrown))) * inLancet;

  float alt = mod(idxMain, 2.0);
  vec3 cPaneBase = mix(uColorCyan.rgb, uColorViolet.rgb, alt * 0.88);
  vec3 cInnerGold = mix(uColorGold.rgb, vec3(1.0, 0.60, 0.20), 0.32 * tex);
  vec3 cCrownCol = mix(uColorViolet.rgb * 1.15, uColorCyan.rgb * 1.1, 1.0 - alt);

  vec3 lancetCol = cPaneBase;
  lancetCol = mix(lancetCol, cInnerGold, inInnerPetal * 0.90);
  lancetCol = mix(lancetCol, cCrownCol, inCrown * 0.85);
  lancetCol *= (0.58 + 0.78 * tex * caustic) * shimmer * uGlassGlow;

  col = mix(col, lancetCol, inLancet);
  col *= (1.0 - clamp(lancetLead, 0.0, 1.0) * 0.90 * inLancet);
  col += uColorGold.rgb * clamp(lancetGold, 0.0, 1.0) * (0.58 + 0.48 * uAudioHigh + 0.32 * sweepBeam);

  // 3. INTER-LANCET GOLD & VIOLET SPACER PANES
  float dSpacer = sdLancet(pHalf, rLancetStart + 0.015, rLancetEnd - 0.03, halfChord * 0.40);
  float inSpacer = (1.0 - smoothstep(-0.003, 0.003, dSpacer)) * (1.0 - inLancet);
  float spacerLead = (1.0 - smoothstep(0.0, leadW * 0.75, abs(dSpacer)))
                   + (1.0 - smoothstep(0.0, leadW * 0.45, abs(pHalf.y))) * inSpacer;
  vec3 spacerCol = mix(uColorGold.rgb * 0.95, uColorViolet.rgb * 1.1, smoothstep(rLancetStart + 0.14, rLancetEnd - 0.10, pHalf.x));
  spacerCol *= (0.58 + 0.68 * tex) * shimmer * uGlassGlow;
  col = mix(col, spacerCol, inSpacer);
  col *= (1.0 - clamp(spacerLead, 0.0, 1.0) * 0.88 * inSpacer);
  col += uColorGold.rgb * (1.0 - smoothstep(0.0, goldW * 1.15, abs(dSpacer))) * (1.0 - inLancet) * 0.48;

  // 4. OUTER MEDALLIONS (clockwise counter-rotating quatrefoil oculi!)
  float oculusRad = min(rOculus * sin(sector * 0.48) * 0.78, 0.092);
  vec2 pOc = pOcSec - vec2(rOculus, 0.0);
  float dOculus = sdCircle(pOc, oculusRad);
  float inOculus = 1.0 - smoothstep(-0.003, 0.003, dOculus);

  float lobeR = oculusRad * 0.43;
  float lobeDist = 10.0;
  lobeDist = min(lobeDist, sdCircle(pOc - vec2(lobeR, 0.0), lobeR * 0.78));
  lobeDist = min(lobeDist, sdCircle(pOc - vec2(-lobeR, 0.0), lobeR * 0.78));
  lobeDist = min(lobeDist, sdCircle(pOc - vec2(0.0, lobeR), lobeR * 0.78));
  lobeDist = min(lobeDist, sdCircle(pOc - vec2(0.0, -lobeR), lobeR * 0.78));
  float inQuat = (1.0 - smoothstep(-0.003, 0.003, lobeDist)) * inOculus;
  float dCenterGem = sdCircle(pOc, oculusRad * 0.25);
  float inCenterGem = 1.0 - smoothstep(-0.003, 0.003, dCenterGem);

  float ocLead = (1.0 - smoothstep(0.0, leadW * 0.90, abs(dOculus)))
               + (1.0 - smoothstep(0.0, leadW * 0.58, abs(lobeDist))) * inOculus
               + (1.0 - smoothstep(0.0, leadW * 0.45, abs(dCenterGem))) * inOculus;
  float ocGold = (1.0 - smoothstep(leadW * 0.55, leadW * 0.55 + goldW, abs(dOculus)))
               + (1.0 - smoothstep(leadW * 0.32, leadW * 0.32 + goldW, abs(lobeDist))) * inOculus;

  float altOc = mod(idxOc, 2.0);
  vec3 ocBg = mix(uColorViolet.rgb * 0.72, uColorGold.rgb * 0.65, 0.5 + 0.5 * altOc);
  vec3 ocPetalCol = mix(uColorCyan.rgb, uColorViolet.rgb * 1.15, altOc);
  vec3 ocCol = mix(ocBg, ocPetalCol * 1.25, inQuat);
  ocCol = mix(ocCol, mix(uColorGold.rgb, vec3(1.0), 0.52), inCenterGem);
  ocCol *= (0.72 + 0.55 * tex) * (0.85 + 0.42 * sweepBeam + 0.35 * uAudioLow) * uGlassGlow;

  col = mix(col, ocCol, inOculus);
  col *= (1.0 - clamp(ocLead, 0.0, 1.0) * 0.92 * inOculus);
  col += uColorGold.rgb * clamp(ocGold, 0.0, 1.0) * (0.75 + 0.42 * uAudioHigh);

  // 5. OUTER ARCHITECTURAL GOLD RIM & AMBIENT HALO
  float outerRim = (1.0 - smoothstep(0.0, leadW * 1.5, abs(r - rOuter)))
                 + (1.0 - smoothstep(0.0, leadW * 0.95, abs(r - (rOuter + 0.022))));
  col += uColorGold.rgb * clamp(outerRim, 0.0, 1.0) * (0.95 + 0.42 * uAudioHigh);
  totalMask = max(totalMask, clamp(outerRim, 0.0, 1.0));

  float halo = exp(-max(r - rOuter, 0.0) * 16.0) * step(rOuter, r) * 0.42;
  col += mix(uColorCyan.rgb, uColorViolet.rgb, 0.5) * halo * (0.72 + 0.5 * uAudioLow);

  float holeMask = smoothstep(rGap - 0.008, rGap + 0.004, r);
  float outerCut = 1.0 - smoothstep(rOuter + 0.035, rOuter + 0.12, r);
  col *= holeMask * outerCut;

  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = clamp(max(totalMask * 0.96, smoothstep(0.03, 0.42, peak)), 0.0, 1.0) * holeMask * outerCut;
  gl_FragColor = vec4(finalCol, alpha);
}
