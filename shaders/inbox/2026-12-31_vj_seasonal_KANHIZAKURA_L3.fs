/*{
  "DESCRIPTION": "KANHIZAKURA_001 - Seasonal Early Sakura (Atami / Okinawa Motobu Yaedake Sakura Matsuri, Jan 9-31) v3 Layer 3 transparent overlay with tumbling glowing five-petal cherry blossoms, sweeping neon-pink wind ribbons, and champagne-gold sparkles on pure black background",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["SEASONAL", "KANHIZAKURA", "SAKURA", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.40, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorPetal", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.56, 1.0] },
    { "NAME": "uColorBlush", "TYPE": "color", "DEFAULT": [1.0, 0.72, 0.86, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.34, 1.0] }
  ]
}*/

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

// Smooth polar 5-petal sakura blossom silhouette with subtle petal tip notch
vec2 blossomLayer(vec2 uv, float t, float gridScale, float driftX, float fallY, float densityBoost, float seedShift) {
  vec2 g = uv * gridScale;
  g.y += t * fallY;
  g.x -= t * driftX + sin(uv.y * 2.1 + t * 0.8 + seedShift) * 0.26;
  vec2 id = floor(g);
  vec2 cell = fract(g) - 0.5;
  float rnd = hash21(id + seedShift * 13.7);
  float thresh = clamp(0.75 - 0.20 * densityBoost, 0.40, 0.88);
  float present = step(thresh, rnd);

  vec2 offset = (vec2(fract(rnd * 19.3), fract(rnd * 37.7)) - 0.5) * 0.20;
  float spin = t * (0.65 + rnd * 1.15) * (fract(rnd * 5.7) > 0.5 ? 1.0 : -1.0) + rnd * 6.28318;
  vec2 lp = (cell - offset) * rot2(spin);

  // Gentle 3D tumble foreshortening
  float tilt = 0.62 + 0.38 * abs(cos(t * (1.1 + rnd * 1.2) + rnd * 11.0));
  lp.x /= max(tilt, 0.42);

  float r = length(lp);
  float ang = atan(lp.y, lp.x);
  float sz = 0.24 + 0.09 * fract(rnd * 9.1);

  // 5 broad rounded lobes with a soft central dimple at each petal tip
  float lobeWave = cos(5.0 * ang);
  float notch = 0.14 * pow(max(0.0, lobeWave), 10.0);
  float petalRadius = sz * (0.58 + 0.40 * lobeWave - notch);
  float d = r - petalRadius;

  // Compact edge fade guarantees zero clipping across cell boundaries
  float edgeFade = exp(-dot(cell - offset, cell - offset) * 12.0);
  float fill = exp(-max(d, 0.0) * 30.0) * 0.85;
  float rim = exp(-abs(d) * 52.0) * 0.82;
  float body = (fill + rim) * edgeFade * present;
  float core = exp(-r * 24.0) * edgeFade * present;
  return vec2(body, core);
}

// Sparkling wind-borne champagne-gold sakura dust
float sparkleLayer(vec2 uv, float t, float gridScale, float driftX, float fallY, float densityBoost) {
  vec2 g = uv * gridScale;
  g.y += t * fallY;
  g.x -= t * driftX + sin(uv.y * 3.1 + t * 1.1) * 0.18;
  vec2 id = floor(g);
  vec2 cell = fract(g) - 0.5;
  float rnd = hash21(id + gridScale * 2.11);
  float thresh = clamp(0.84 - 0.14 * densityBoost, 0.52, 0.92);
  float mask = step(thresh, rnd);
  vec2 offset = (vec2(fract(rnd * 23.1), fract(rnd * 41.9)) - 0.5) * 0.28;
  float dist = length(cell - offset);
  float twinkle = 0.48 + 0.52 * sin(t * (4.5 + rnd * 5.0) + rnd * 31.0);
  float cellFade = exp(-dist * dist * 18.0);
  return (exp(-dist * 38.0) + exp(-dist * 14.0) * 0.25) * cellFade * mask * twinkle;
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y) * uScale;
  float t = TIME * uSpeed;
  float beat = 1.0 + 0.26 * uAudioLow;

  // Pure black background for Layer 3 transparency
  vec3 col = vec3(0.0);

  // Motion 1: Sweeping luminous sakura wind-stream silk ribbons across full 16:9 width
  for (int i = 0; i < 3; i++) {
    float fi = float(i);
    float freq = 1.65 + fi * 0.55;
    float yCurve = -0.32 + fi * 0.32 + 0.18 * sin(uv.x * freq - t * (0.95 + fi * 0.25) + fi * 2.1);
    float dLine = abs(uv.y - yCurve);
    float ribbonCore = exp(-dLine * 52.0);
    float ribbonHalo = exp(-dLine * 14.0) * 0.16;
    vec3 rCol = mix(uColorPetal.rgb, uColorBlush.rgb, 0.45 + 0.35 * sin(uv.x * 2.5 - t + fi));
    col += rCol * (ribbonCore * 0.68 + ribbonHalo) * beat * 0.72;
  }

  // Motion 2: Two independent parallax layers of rounded five-petal Kanhizakura blossoms
  vec2 bNear = blossomLayer(uv, t, 2.8, 0.50, 0.36, uDensity, 1.0);
  vec2 bFar = blossomLayer(uv + vec2(1.7, 2.3), t * 0.78, 4.9, 0.34, 0.25, uDensity, 2.7);

  vec3 petalNearCol = mix(uColorPetal.rgb, uColorBlush.rgb, 0.32);
  col += petalNearCol * bNear.x * 1.15 * beat;
  col += uColorGold.rgb * bNear.y * 1.65 * (0.88 + 0.55 * uAudioHigh);

  vec3 petalFarCol = mix(uColorPetal.rgb, uColorBlush.rgb, 0.62);
  col += petalFarCol * bFar.x * 0.78;
  col += uColorGold.rgb * bFar.y * 1.15 * (0.82 + 0.50 * uAudioHigh);

  // Sparkling gold sakura dust across full frame
  float sp1 = sparkleLayer(uv, t, 9.5, 0.62, 0.42, uDensity);
  float sp2 = sparkleLayer(uv + vec2(2.4, -1.1), t * 0.72, 15.0, 0.38, 0.28, uDensity);
  col += mix(uColorGold.rgb, vec3(1.0, 0.94, 0.88), 0.42) * (sp1 * 1.45 + sp2 * 0.95) * (0.82 + 0.68 * uAudioHigh);

  // v3 exponential shoulder roll-off, pure-black transparent background, single-layer luminance alpha
  col *= uGlow * (0.92 + 0.24 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.015, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
