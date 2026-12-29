/*{
  "DESCRIPTION": "Cyberpunk_001 - Full-bleed neon rain-grid laser city v3 with sweeping cyan/magenta beams (replacement for broken Cyberpunk)",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Cyberpunk", "L4"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.20, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 34.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorA", "TYPE": "color", "DEFAULT": [0.04, 0.96, 1.0, 1.0] },
    { "NAME": "uColorB", "TYPE": "color", "DEFAULT": [1.0, 0.14, 0.72, 1.0] },
    { "NAME": "uColorGold", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.24, 1.0] }
  ]
}*/

float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Vertical neon rain streams
  float laneX = uv.x * uDensity;
  float id = floor(laneX);
  float fx = abs(fract(laneX) - 0.5);
  float rnd = hash11(id * 1.9 + 2.3);
  float drop = fract(uv.y * (1.2 + rnd * 1.5) + t * (0.9 + rnd * 1.3) + rnd * 5.0);
  float rain = exp(-fx * 28.0) * pow(drop, 4.0);

  // Diagonal cybernetic skyscraper light beams
  float b1 = exp(-abs(fract((uv.x * 1.4 + uv.y * 0.4) - t * 0.28) - 0.5) * 32.0);
  float b2 = exp(-abs(fract((uv.x * 1.2 - uv.y * 0.5) + t * 0.22) - 0.5) * 36.0);

  // Horizontal scanline pulse bar
  float scan = exp(-abs(uv.y - sin(t * 0.9) * 0.45) * 18.0);

  vec3 col = mix(uColorA.rgb, uColorB.rgb, step(0.5, rnd)) * rain * 1.35;
  col += uColorB.rgb * b1 * 0.65 + uColorA.rgb * b2 * 0.55;
  col += mix(uColorGold.rgb, vec3(1.0), 0.45) * scan * (0.55 + 0.65 * uAudioHigh);

  col *= uGlow * (0.94 + 0.30 * uAudioLow);
  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.02, 0.35, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
