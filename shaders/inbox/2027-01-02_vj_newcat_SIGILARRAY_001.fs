/*{
  "DESCRIPTION": "SIGILARRAY_001 - Transparent Layer 3 geometric sacred sigil matrix v3 hero shader with rotating hexagonal glyphs, pulsing connecting filaments, and harmonic outer arcs",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SIGILARRAY", "L3", "hero"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.92, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.6 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.38, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uArrayDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.5, "MAX": 5.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorPrimary", "TYPE": "color", "DEFAULT": [0.12, 0.94, 1.0, 1.0] },
    { "NAME": "uColorSecondary", "TYPE": "color", "DEFAULT": [0.96, 0.26, 0.84, 1.0] },
    { "NAME": "uColorAccent", "TYPE": "color", "DEFAULT": [1.0, 0.80, 0.24, 1.0] }
  ]
}*/


float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.5);
  return fract(p.x * p.y);
}


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float sdHex(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}


void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;


  float beat = 1.0 + 0.16 * uAudioLow;
  vec2 p = rot2(t * 0.08) * (uv * uScale);
  vec3 col = vec3(0.0);


  // Tiled sacred sigil array across full frame (transparent background)
  vec2 grid = p * uArrayDensity;
  vec2 cellId = floor(grid);
  vec2 cellUv = fract(grid) - 0.5;
  float seed = hash21(cellId);


  float cellSpin = t * (0.45 + 0.35 * seed) * ((seed > 0.5) ? 1.0 : -1.0);
  vec2 lp = rot2(cellSpin) * cellUv;
  float lr = length(lp);


  // Inner rotating hex rune
  float hexOuter = abs(sdHex(lp, 0.28 * beat));
  float hexInner = abs(sdHex(rot2(0.5235988) * lp, 0.17 * beat));
  float sigilLine = exp(-hexOuter * 78.0) * 1.25 + exp(-hexInner * 86.0) * 1.15;
  float sigilGlow = exp(-hexOuter * 18.0) * 0.32 + exp(-hexInner * 20.0) * 0.26;


  // Radial rune spokes
  float spokeAng = atan(lp.y, lp.x);
  float spokeWave = abs(sin(spokeAng * 3.0));
  float spokeLine = exp(-spokeWave * 28.0) * (1.0 - smoothstep(0.18, 0.36, lr)) * smoothstep(0.05, 0.11, lr);


  vec3 cellCol = mix(uColorPrimary.rgb, uColorSecondary.rgb, seed);
  float pulse = 0.65 + 0.35 * sin(t * 2.4 + seed * 19.0);
  col += cellCol * (sigilLine + sigilGlow) * pulse;
  col += mix(uColorAccent.rgb, vec3(1.0), 0.35) * spokeLine * (0.65 + 0.65 * uAudioMid);


  // Corner luminous nodes on each cell
  float cornerDist = length(abs(cellUv) - vec2(0.5));
  float nodeSpark = exp(-cornerDist * 38.0) + exp(-cornerDist * 12.0) * 0.28;
  col += uColorAccent.rgb * nodeSpark * (0.75 + 0.75 * uAudioHigh);


  // Large central interlocking sigil ring (hero focal element)
  vec2 cp = rot2(-t * 0.22) * p;
  float cr = length(cp);
  float bigHexA = abs(sdHex(cp, 0.68 * beat));
  float bigHexB = abs(sdHex(rot2(0.5235988 + t * 0.31) * cp, 0.56 * beat));
  float bigCircle = abs(cr - 0.78 * beat);


  col += uColorPrimary.rgb * (exp(-bigHexA * 68.0) * 1.35 + exp(-bigHexA * 14.0) * 0.35);
  col += uColorSecondary.rgb * (exp(-bigHexB * 72.0) * 1.30 + exp(-bigHexB * 15.0) * 0.32);
  col += mix(uColorAccent.rgb, vec3(1.0), 0.4) * (exp(-bigCircle * 85.0) * 1.15 + exp(-bigCircle * 18.0) * 0.28) * (0.75 + 0.45 * uAudioLow);


  // Final v3 exponential tone mapping + Layer 3 luma-based alpha on pure black background
  col *= uGlow * (0.94 + 0.28 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.34, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
