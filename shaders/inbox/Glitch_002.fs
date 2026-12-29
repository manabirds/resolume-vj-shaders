/*{
  "DESCRIPTION": "Glitch_002 - Full-bleed vertical datamosh column tear & block-burst glitch v3 with neon emerald/cobalt RGB split and strobe scanlines",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Glitch", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uCols", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "uGlitchAmt", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.05, 1.0, 0.62, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [0.16, 0.56, 1.0, 1.0] },
    { "NAME": "uColorAccent", "TYPE": "color", "DEFAULT": [1.0, 0.22, 0.58, 1.0] }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

float blockLayer(vec2 uv, float cols, float rows, float t, float amt) {
  vec2 cell = vec2(floor(uv.x * cols), floor(uv.y * rows));
  vec2 f = fract(vec2(uv.x * cols, uv.y * rows)) - 0.5;
  float tick = floor(t * 7.5 + cell.x * 0.37);
  float r = hash21(cell + tick * 1.13);
  float on = step(0.84 - 0.22 * amt, r);
  float box = (1.0 - smoothstep(0.32, 0.48, abs(f.x))) * (1.0 - smoothstep(0.28, 0.46, abs(f.y)));
  return on * box * (0.65 + 0.35 * sin(t * 14.0 + r * 6.2831853));
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Vertical column tearing offset (distinct from horizontal Glitch_001)
  float colId = floor(uv.x * uCols);
  float colRnd = hash21(vec2(colId, floor(t * 6.0)));
  float tear = (colRnd - 0.5) * 0.26 * uGlitchAmt * step(0.62, hash21(vec2(colId, floor(t * 3.5) + 7.1)));

  // RGB chromatic split vertically across torn columns
  float split = (0.018 + 0.032 * uAudioHigh) * uGlitchAmt;
  vec2 uvR = vec2(uv.x, uv.y + tear + split);
  vec2 uvG = vec2(uv.x, uv.y + tear);
  vec2 uvB = vec2(uv.x, uv.y + tear - split);

  float bR = blockLayer(uvR, uCols, 14.0, t, uGlitchAmt);
  float bG = blockLayer(uvG, uCols, 14.0, t, uGlitchAmt);
  float bB = blockLayer(uvB, uCols, 14.0, t, uGlitchAmt);

  // Fine vertical digital rain ticks along torn seams
  float seam = exp(-abs(fract(uv.x * uCols) - 0.5) * 28.0);
  float seamPulse = pow(max(0.0, sin(uv.y * 18.0 + t * 9.0 + colId * 2.1)), 6.0);
  float streak = seam * seamPulse * (0.55 + 0.65 * uAudioLow);

  // Horizontal sweeping strobe tear bar
  float sweepY = fract(t * 0.38) * 1.1 - 0.55;
  float sweepBar = exp(-abs(uv.y - sweepY) * 22.0) * (0.65 + 0.55 * uAudioHigh);

  vec3 col = vec3(0.0);
  col += uColorAccent.rgb * bR * 1.18 + uColorA.rgb * bG * 1.15 + uColorB.rgb * bB * 1.25;
  col += mix(uColorA.rgb, vec3(1.0), 0.42) * streak * 0.95;
  col += mix(uColorB.rgb, vec3(1.0), 0.50) * sweepBar * 0.72;

  // Subtle CRT scanline grid so dark areas still feel alive
  float scan = 0.05 * (0.5 + 0.5 * sin(gl_FragCoord.y * 1.5 - t * 6.0));
  col += mix(uColorA.rgb, uColorB.rgb, 0.5) * scan;

  col *= uGlow * (0.94 + 0.32 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
