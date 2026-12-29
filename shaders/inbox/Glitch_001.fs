/*{
  "DESCRIPTION": "Glitch_001 - Full-bleed high-energy cyberpunk RGB slice glitch v3 with sync wave bursts, scanlines, and luminous tear flashes",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Glitch", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uSliceScale", "TYPE": "float", "DEFAULT": 16.0, "MIN": 6.0, "MAX": 36.0 },
    { "NAME": "uGlitchAmt", "TYPE": "float", "DEFAULT": 0.78, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.04, 0.94, 1.0, 1.0] },
    { "NAME": "uColorMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.12, 0.68, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.88, 0.44, 1.0] }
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
  p += dot(p, p + 19.19);
  return fract(p.x * p.y);
}

// Sharp glowing horizontal glitch bar field with RGB chromatic shift
float glitchBand(vec2 uv, float rows, float t, float seed, float amt) {
  float yIdx = floor(uv.y * rows);
  float tStep = floor(t * (3.5 + 2.5 * hash11(seed + 1.7)));
  float rnd = hash21(vec2(yIdx, tStep + seed * 13.7));
  float isOn = smoothstep(0.68 - 0.24 * amt, 0.92, rnd);

  float shift = (hash21(vec2(yIdx + 7.1, tStep * 1.3 + seed)) - 0.5) * 0.65 * amt;
  float xWrap = fract((uv.x + shift) * (2.5 + 3.5 * hash11(yIdx + seed)) + t * (0.4 + 0.8 * rnd));
  float segWidth = 0.12 + 0.48 * hash21(vec2(yIdx * 1.9, tStep + 3.1));
  float bar = 1.0 - smoothstep(segWidth * 0.35, segWidth, abs(xWrap - 0.5));

  float yLocal = abs(fract(uv.y * rows) - 0.5);
  float yEdge = exp(-yLocal * 7.5);
  return isOn * bar * yEdge;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;
  float amt = uGlitchAmt * (0.78 + 0.52 * uAudioLow);

  // Rhythmic horizontal micro-jitter slices
  float sliceId = floor(uv.y * uSliceScale);
  float jitterGate = pow(max(0.5 + 0.5 * sin(t * 6.5 + sliceId * 1.9), 0.0), 4.0);
  float dx = (hash11(sliceId + floor(t * 10.0) * 0.37) - 0.5) * 0.16 * amt * jitterGate;

  // RGB chromatic offset for authentic cyberpunk tear energy
  float chroma = (0.018 + 0.032 * uAudioHigh) * amt;
  float rCh = glitchBand(uv + vec2(dx + chroma, 0.0), uSliceScale, t, 1.0, amt)
            + glitchBand(uv + vec2(dx * 0.6 + chroma, 0.0), uSliceScale * 2.1, t * 1.35, 4.3, amt * 0.85) * 0.72;
  float gCh = glitchBand(uv + vec2(dx, 0.0), uSliceScale, t, 1.0, amt)
            + glitchBand(uv + vec2(dx * 0.6, 0.0), uSliceScale * 2.1, t * 1.35, 4.3, amt * 0.85) * 0.72;
  float bCh = glitchBand(uv + vec2(dx - chroma, 0.0), uSliceScale, t, 1.0, amt)
            + glitchBand(uv + vec2(dx * 0.6 - chroma, 0.0), uSliceScale * 2.1, t * 1.35, 4.3, amt * 0.85) * 0.72;

  // Travelling vertical sync laser beam across the full 16:9 frame
  float syncY = fract(t * 0.38) * 1.4 - 0.7;
  float syncDist = abs(uv.y - syncY);
  float syncBeam = exp(-syncDist * 38.0) + exp(-syncDist * 9.0) * 0.35;

  // Crisp glowing vertical data-stream hairline ticks
  float colX = fract(uv.x * 18.0 + dx * 4.0);
  float colTick = exp(-abs(colX - 0.5) * 28.0) * pow(max(sin(uv.y * 12.0 - t * 7.0 + floor(uv.x * 18.0)), 0.0), 6.0);

  // Subtle high-frequency CRT scanline modulation
  float scan = 0.78 + 0.22 * sin(gl_FragCoord.y * 0.85 - t * 14.0);

  // Compose luminous chromatic glitch energy (NO edgeMask, NO uCenterGap)
  vec3 col = vec3(0.0);
  col += uColorMagenta.rgb * rCh * 1.05;
  col += mix(uColorCyan.rgb, vec3(1.0), 0.35) * gCh * 0.85;
  col += uColorCyan.rgb * bCh * 1.15;

  // Blazing white-gold hot core where RGB bands collide
  float hotCore = pow(clamp(min(rCh, bCh) * 1.4, 0.0, 1.0), 1.4);
  col += mix(uColorGold.rgb, vec3(1.0), 0.65) * hotCore * (0.95 + 0.85 * uAudioHigh);

  // Sync wave & vertical data glitches
  col += mix(uColorCyan.rgb, uColorMagenta.rgb, 0.5 + 0.5 * sin(uv.x * 5.0 - t * 2.4)) * syncBeam * (0.55 + 0.55 * uAudioLow);
  col += uColorGold.rgb * colTick * (0.45 + 0.45 * uAudioHigh);

  col *= scan * uGlow * (0.92 + 0.38 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
