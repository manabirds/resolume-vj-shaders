/*{
  "DESCRIPTION": "DECOLINE_001 - Full-bleed luxury Art Deco kinetic lattice v3 with counter-scrolling chevrons, diamond arches, and sweeping gold sheen",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DECOLINE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.2, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.22, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.78, 0.28, 1.0] },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.06, 0.86, 1.0, 1.0] },
    { "NAME": "uColorViolet", "TYPE": "color", "DEFAULT": [0.58, 0.20, 1.0, 1.0] }
  ]
}*/

const float PI = 3.14159265359;

float decoLine(float d, float lw) {
  float aa = max(fwidth(d), 0.004) * lw;
  float core = exp(-abs(d) / max(aa * 1.15, 0.005));
  float halo = exp(-abs(d) * (16.0 / lw)) * 0.42;
  return core + halo;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Full-bleed symmetrical Art Deco tiling (NO edgeMask, NO uCenterGap)
  vec2 p = uv * uScale;
  float lw = max(uLineWidth, 0.5);

  // Layer 1: Upward-scrolling Art Deco fan-arches (classic scalloped shells)
  vec2 pFan = vec2(p.x, p.y - t * 0.42);
  vec2 fCell = fract(pFan) - 0.5;
  float fRow = floor(pFan.y);
  if (mod(fRow, 2.0) > 0.5) {
    pFan.x += 0.5;
    fCell = fract(pFan) - 0.5;
  }
  vec2 fLocal = vec2(fCell.x, fCell.y + 0.45);
  float rFan = length(fLocal);
  float aFan = atan(fLocal.x, max(fLocal.y, 0.001));

  // Nested concentric Deco arches (4 crisp golden arcs per tile)
  float archD = 10.0;
  archD = min(archD, abs(rFan - 0.30));
  archD = min(archD, abs(rFan - 0.44));
  archD = min(archD, abs(rFan - 0.58));
  archD = min(archD, abs(rFan - 0.72));
  float archGlow = decoLine(archD, lw) * step(rFan, 0.78);

  // Sunburst radial ribs inside each fan shell
  float spokeWave = abs(sin(aFan * 7.0)) * rFan;
  float spokes = decoLine(spokeWave, lw * 0.9) * smoothstep(0.18, 0.30, rFan) * (1.0 - smoothstep(0.68, 0.74, rFan));

  // Layer 2: Downward counter-scrolling stepped diamond / chevron lattice
  vec2 pDia = vec2(p.x * 1.15, p.y + t * 0.32);
  vec2 dCell = abs(fract(pDia) - 0.5);
  float manh = dCell.x + dCell.y;
  float dOuter = abs(manh - 0.48);
  float dMid   = abs(manh - 0.32);
  float dInner = abs(manh - 0.16);
  float diamondGlow = decoLine(min(dOuter, min(dMid, dInner)), lw * 0.92);

  // Crisp Art Deco diamond jewel centers
  float centerGem = exp(-manh * 14.0) * (0.75 + 0.55 * uAudioLow);

  // Layer 3: Vertical hairline mullions framing the Deco panels
  float pillarD = abs(fract(p.x + 0.5) - 0.5);
  float pillars = decoLine(pillarD, lw * 0.85) * 0.65;

  // Dynamic travelling gold specular wave sweeping outward & diagonally
  float sweep1 = pow(max(0.5 + 0.5 * sin(uv.x * 4.5 + uv.y * 2.2 - t * 2.6), 0.0), 6.0);
  float sweep2 = pow(max(0.5 + 0.5 * cos(length(uv) * 7.5 - t * 3.1 + uAudioLow * 1.6), 0.0), 5.0);
  float sweep = clamp(sweep1 + sweep2 * 0.75, 0.0, 1.5);

  // Rich backlit jewel-glass backing inside alternating Deco diamonds
  float altRow = mod(floor(pDia.x) + floor(pDia.y), 2.0);
  vec3 tileTint = mix(uColorCyan.rgb * 0.16, uColorViolet.rgb * 0.20, altRow);
  tileTint *= (0.45 + 0.75 * sweep2) * smoothstep(0.05, 0.42, manh);

  // Compose final luxury Art Deco color palette
  vec3 col = vec3(0.0);
  col += tileTint;
  col += uColorGold.rgb * (archGlow * 0.72 + spokes * 0.45 + pillars * 0.42);
  col += mix(uColorCyan.rgb, uColorGold.rgb, 0.35 + 0.35 * sweep1) * (diamondGlow * 0.68);
  col += mix(uColorGold.rgb, vec3(1.0, 0.96, 0.85), 0.52) * (centerGem * (1.05 + 0.65 * uAudioHigh));
  col += vec3(1.0, 0.92, 0.72) * sweep * (archGlow * 0.45 + diamondGlow * 0.38) * (0.75 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.34 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.40, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
