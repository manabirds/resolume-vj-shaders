/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "GLITCHCORE_001: Aggressive Datamosh Block Tear with multi-scale quantized corruption blocks, violently shifted neon magenta/cyan/green scan slices, hard RGB channel desync, dead-pixel strobe bands, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["GLITCHCORE", "GLITCH", "CHAOS", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Glitch Rate", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uTearAmt", "LABEL": "Block Tear", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.1, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Neon Gain", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float evalPattern(vec2 p, float t) {
  float bar = abs(fract(p.x * 7.0 + floor(p.y * 12.0) * 0.27 - t * 2.4) - 0.5);
  float ring = abs(length(p) - (0.32 + 0.14 * sin(t * 4.5)));
  return max(step(bar, 0.16), step(ring, 0.032));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;
  float qt = floor(t * 11.0);

  vec2 p = uv * (1.0 - uAudioBass * 0.18);

  // Multi-scale block corruption displacement
  vec2 b1 = floor(p * vec2(6.0, 14.0));
  vec2 b2 = floor(p * vec2(18.0, 32.0));
  float r1 = hash21(b1 + qt * 3.17);
  float r2 = hash21(b2 + qt * 7.91);
  float tear1 = step(0.62 - uAudioHigh * 0.25, r1) * (r1 - 0.5) * 0.42 * uTearAmt;
  float tear2 = step(0.76 - uAudioHigh * 0.20, r2) * (r2 - 0.5) * 0.18 * uTearAmt;
  p.x += tear1 + tear2;
  p.y += step(0.86, r1) * (r2 - 0.5) * 0.14 * uTearAmt;

  // Hard RGB channel desync
  float split = (0.018 + 0.045 * uAudioHigh + px * 3.0) * uTearAmt;
  float cR = evalPattern(p + vec2(split, 0.0), t);
  float cG = evalPattern(p, t);
  float cB = evalPattern(p - vec2(split, split * 0.35), t);

  vec3 col = vec3(0.010, 0.004, 0.014);
  vec3 raw = vec3(cR, cG, cB);
  vec3 acid = vec3(
    cR * 1.58 + cG * 0.22,
    cG * 1.54 + cB * 0.18,
    cB * 1.62 + cR * 0.38
  );
  col += acid * (0.85 + uAudioHigh * 0.85);

  // Random solid dead-block / glitch flash rectangles
  float blkFlash = step(0.90 - uAudioBass * 0.08, r1);
  vec3 errCol = r2 < 0.33 ? vec3(1.62, 0.12, 0.55) : (r2 < 0.66 ? vec3(0.10, 1.55, 1.42) : vec3(1.58));
  col = mix(col, errCol, blkFlash * 0.82);

  // Dead pixel horizontal scan tears
  float deadRow = step(0.96, hash21(vec2(floor(uv.y * 90.0), qt * 1.7)));
  col += raw * deadRow * 1.4;

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
