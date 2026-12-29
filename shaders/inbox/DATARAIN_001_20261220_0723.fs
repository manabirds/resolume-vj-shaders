/*{
  "DESCRIPTION": "DATARAIN_001 - Full-bleed dual-layer parallax cyberpunk digital rain v3 with glyph bars, blazing droplet heads, and surge waves",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["DATARAIN", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 44.0, "MIN": 18.0, "MAX": 80.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorCyan", "TYPE": "color", "DEFAULT": [0.05, 0.95, 0.88, 1.0] },
    { "NAME": "uColorViolet", "TYPE": "color", "DEFAULT": [0.56, 0.22, 1.0, 1.0] },
    { "NAME": "uColorHead", "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.78, 1.0] }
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

// Procedural glyph-like segmented digital character inside each cell
float glyphPattern(vec2 local, vec2 cellId, float t) {
  float flick = floor(t * (2.5 + 3.5 * hash21(cellId)));
  vec2 sub = floor(local * vec2(3.0, 4.0));
  float on = step(0.40, hash21(cellId * 3.7 + sub + flick * 0.17));
  // Crisp margins around each sub-pixel bar
  vec2 fSub = fract(local * vec2(3.0, 4.0)) - 0.5;
  float dotMask = (1.0 - smoothstep(0.18, 0.46, abs(fSub.x))) * (1.0 - smoothstep(0.18, 0.46, abs(fSub.y)));
  return on * dotMask;
}

vec3 rainLayer(vec2 uv, float cols, float t, float seed, float audioH, vec3 cTrail, vec3 cHead) {
  float rows = cols * 0.62;
  vec2 p = vec2(uv.x * cols, uv.y * rows);
  float colId = floor(p.x);
  float colLocalX = fract(p.x);

  float speedMult = 0.55 + 1.15 * hash11(colId * 1.37 + seed);
  float phase = hash11(colId * 2.91 + seed * 3.1) * rows;
  float streamY = mod(p.y + t * speedMult * 6.2 + phase, rows);
  float headDist = streamY / max(rows, 1.0); // 0 right at bright falling droplet head, -> 1 trailing up

  // Sharp glowing trail tail + extra blazing head flare
  float tail = exp(-headDist * (3.6 + 2.2 * hash11(colId + seed * 7.3)));
  float head = exp(-headDist * 26.0);
  float headGlow = exp(-headDist * 9.5) * 0.42;

  // Glyph cells inside each falling column
  vec2 cellId = vec2(colId, floor(p.y + t * speedMult * 1.8));
  vec2 cellLocal = vec2(colLocalX, fract(p.y));
  float margin = smoothstep(0.06, 0.22, colLocalX) * (1.0 - smoothstep(0.78, 0.94, colLocalX));
  float glyph = glyphPattern(cellLocal, cellId + seed * 19.0, t) * margin;

  // Soft vertical column bloom aura behind the glyphs
  float colAura = exp(-abs(colLocalX - 0.5) * 5.8) * (tail * 0.34 + headGlow * 0.65);

  vec3 col = vec3(0.0);
  col += cTrail * (glyph * tail * 1.15 + colAura);
  col += cHead * (glyph * head * (1.55 + 0.85 * audioH) + head * exp(-abs(colLocalX - 0.5) * 7.0) * 0.65);
  return col;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Dual parallax digital rain layers (full-bleed 16:9, NO edgeMask, NO uCenterGap)
  vec3 front = rainLayer(uv + vec2(0.0, 0.0), uColumns, t, 1.1, uAudioHigh, uColorCyan.rgb, uColorHead.rgb);
  vec3 back  = rainLayer(uv + vec2(0.17, 0.0), uColumns * 1.45, t * 0.68, 7.3, uAudioHigh * 0.7, uColorViolet.rgb, uColorCyan.rgb) * 0.58;

  // Diagonal audio-reactive surge wave sweeping smoothly across the streams
  float surge = pow(max(0.5 + 0.5 * sin(uv.x * 3.8 + uv.y * 1.6 - t * 2.4), 0.0), 6.0);
  vec3 col = (front + back) * (1.0 + 0.55 * surge * (0.55 + 0.65 * uAudioLow));
  col *= uGlow * (0.94 + 0.34 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
