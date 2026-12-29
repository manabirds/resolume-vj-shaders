/*{
  "DESCRIPTION": "LIGHTTUBE_001 - Full-bleed kinetic DMX LED neon tube truss v3 with symmetrical pixel-chase waves and glowing end-cap nodes",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LIGHTTUBE", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uRows", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.28, "MIN": -0.6, "MAX": 0.6 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.04, 0.92, 1.0, 1.0] },
    { "NAME": "uColorMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.16, 0.72, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.85, 0.42, 1.0] }
  ]
}*/

const float PI = 3.14159265359;

float sdBox(vec2 p, vec2 b) {
  vec2 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0);
}

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Full-bleed symmetrical mainstage LED light-tube array (NO edgeMask, NO uCenterGap)
  vec2 symUv = vec2(abs(uv.x), uv.y);

  // Perspective depth tilt + smooth sway animation
  float sway = uTilt + 0.14 * sin(t * 0.65);
  vec2 p = rot2(sway * (symUv.x > 0.0 ? 0.55 : -0.55)) * symUv;

  float rows = max(uRows, 3.0);
  float yScaled = p.y * rows + 0.5 * sin(t * 0.5 + symUv.x * 1.4);
  float rowId = floor(yScaled);
  float yLocal = fract(yScaled) - 0.5;

  // Tube repetition horizontally inside each row
  float xFreq = 1.65;
  float xScroll = p.x * xFreq - t * (0.28 + 0.08 * mod(abs(rowId), 3.0));
  float tubeId = floor(xScroll);
  float xLocal = fract(xScroll) - 0.5;

  // Rounded capsule light tube geometry
  vec2 tubeLocal = vec2(xLocal, yLocal * 1.45);
  float halfLen = 0.36;
  float dTube = sdBox(tubeLocal, vec2(halfLen, 0.065)) - 0.035;

  // Crisp LED white core + saturated neon tube body + wide club haze halo
  float core = exp(-max(dTube, 0.0) * 65.0) * (1.0 - smoothstep(0.0, 0.03, dTube));
  float neon = exp(-max(dTube, 0.0) * 16.0);
  float haze = exp(-max(dTube, 0.0) * 5.2) * 0.34;

  // Glowing end-cap hardware sockets on both ends of each LED tube
  float dCap = min(length(tubeLocal - vec2(halfLen, 0.0)), length(tubeLocal + vec2(halfLen, 0.0))) - 0.055;
  float capGlow = exp(-max(dCap, 0.0) * 38.0);

  // DMX pixel-chase intensity racing along each tube and cascading across rows
  float segPos = clamp((xLocal + halfLen) / (2.0 * halfLen), 0.0, 1.0);
  float chase1 = pow(max(0.5 + 0.5 * sin(segPos * 6.28318 - t * 4.8 + rowId * 0.9 + tubeId * 1.7), 0.0), 5.0);
  float chase2 = pow(max(0.5 + 0.5 * cos(length(symUv) * 5.5 - t * 3.4 + rowId * 0.45), 0.0), 4.0);
  float strobe = 0.62 + 0.78 * chase1 + 0.55 * chase2 * (0.75 + 0.65 * uAudioLow);

  // Subtle counter-angled secondary background truss (depth & parallax!)
  vec2 pBack = rot2(-sway * 0.85) * symUv;
  float bRow = abs(fract(pBack.y * (rows * 1.35) + t * 0.18) - 0.5);
  float bTube = exp(-bRow * 24.0) * 0.42;
  float bChase = pow(max(0.5 + 0.5 * sin(pBack.x * 5.0 - t * 3.8 + floor(pBack.y * rows) * 1.3), 0.0), 7.0);

  // Color choreography per row & chase peak (Cyan <-> Magenta <-> White-Gold peak)
  float hueWave = 0.5 + 0.5 * sin(rowId * 0.95 + symUv.x * 1.8 - t * 0.75);
  vec3 tubeCol = mix(uColorCyan.rgb, uColorMagenta.rgb, hueWave);
  vec3 peakCol = mix(uColorGold.rgb, vec3(1.0), 0.65);

  vec3 col = vec3(0.0);
  // Secondary depth truss
  col += mix(uColorMagenta.rgb, uColorCyan.rgb, 1.0 - hueWave) * bTube * (0.35 + 0.95 * bChase);
  // Main kinetic DMX LED tubes
  col += tubeCol * (neon * 0.95 + haze) * strobe;
  col += peakCol * (core * (0.92 + 0.85 * chase1 + 0.45 * uAudioHigh));
  col += uColorGold.rgb * (capGlow * (0.55 + 0.55 * uAudioHigh));

  col *= uGlow * (0.92 + 0.36 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.30);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
