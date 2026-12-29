/*{
  "DESCRIPTION": "EQUALIZER_001 - Full-bleed symmetrical festival LED spectrum analyzer v3 with peak-hold caps and mirror reflection glow",
  "CREDIT": "manabirds / Kiwami VJ-Deck",
  "ISFVSN": "2.0",
  "CATEGORIES": ["EQUALIZER", "L3"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uBars", "TYPE": "float", "DEFAULT": 28.0, "MIN": 12.0, "MAX": 48.0 },
    { "NAME": "uSegs", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 28.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.2 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uColorLow", "TYPE": "color", "DEFAULT": [0.04, 0.92, 1.0, 1.0] },
    { "NAME": "uColorMid", "TYPE": "color", "DEFAULT": [0.64, 0.18, 1.0, 1.0] },
    { "NAME": "uColorPeak", "TYPE": "color", "DEFAULT": [1.0, 0.84, 0.34, 1.0] }
  ]
}*/

float sdBox(vec2 p, vec2 b) {
  vec2 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0);
}

// Smooth lively multi-band spectrum envelope (center = punchy bass, outer = crisp sparkle)
float specLevel(float normIdx, float t, float aLow, float aHigh) {
  float bassBoost = exp(-normIdx * 2.8) * (0.35 + 0.65 * aLow);
  float midWave = 0.5 + 0.5 * sin(t * 4.2 - normIdx * 7.5 + sin(t * 1.9 + normIdx * 3.0));
  float hiWave = 0.5 + 0.5 * cos(t * 7.8 + normIdx * 13.0);
  float env = 0.16 + 0.46 * midWave * (1.0 - 0.35 * normIdx) + 0.38 * bassBoost + 0.24 * hiWave * (0.35 + 0.65 * aHigh);
  return clamp(env, 0.12, 0.96);
}

void main() {
  vec2 res = max(RENDERSIZE.xy, vec2(1.0));
  vec2 uv = (gl_FragCoord.xy - 0.5 * res) / min(res.x, res.y);
  float t = TIME * uSpeed;

  // Full-bleed symmetrical horizon layout (mirror left/right and subtle reflection down)
  float xAbs = abs(uv.x);
  float yAbs = abs(uv.y);

  float barCount = max(uBars, 12.0);
  float xScaled = xAbs * (barCount * 0.55);
  float barIdx = floor(xScaled);
  float barFrac = fract(xScaled) - 0.5;
  float normIdx = clamp(barIdx / max(barCount * 0.55, 1.0), 0.0, 1.0);

  // Main bar height + slightly slower floating peak-hold level
  float lvl = specLevel(normIdx, t, uAudioLow, uAudioHigh);
  float peakLvl = max(lvl, specLevel(normIdx, t - 0.26, uAudioLow, uAudioHigh) * 0.98) + 0.045;
  peakLvl = clamp(peakLvl, 0.15, 0.98);

  // Vertical LED brick quantization (full vertical range 0..0.48)
  float yNorm = yAbs / 0.48;
  float segCount = max(uSegs, 8.0);
  float ySeg = yNorm * segCount;
  float segLocal = fract(ySeg) - 0.5;
  float brickHeight = (floor(ySeg) + 0.5) / segCount;

  // Rounded LED brick SDF
  float dBrick = sdBox(vec2(barFrac, segLocal * 0.72), vec2(0.32, 0.20)) - 0.06;
  float brickMask = 1.0 - smoothstep(-0.02, 0.03, dBrick);
  float brickGlow = exp(-max(dBrick, 0.0) * 14.0) * 0.48;

  // Active lit bricks below live level + faint unlit matrix structure
  float isLit = 1.0 - smoothstep(lvl - 0.04, lvl + 0.02, brickHeight);
  float dimTrack = 0.08 * (1.0 - smoothstep(0.98, 1.02, yNorm));

  // Crisp glowing floating peak-hold cap
  float dPeak = abs(yNorm - peakLvl);
  float peakCap = exp(-dPeak * 48.0) * (1.0 - smoothstep(0.34, 0.48, abs(barFrac)));
  float peakHalo = exp(-dPeak * 12.0) * 0.35 * (1.0 - smoothstep(0.36, 0.50, abs(barFrac)));

  // Horizontal laser horizon baseline cutting crisply through the center
  float horizonCore = exp(-yAbs * 85.0);
  float horizonHalo = exp(-yAbs * 14.0) * 0.45;

  // Subtle background harmonic waveform line pulsing across the frame
  float waveY = 0.18 * sin(uv.x * 9.0 - t * 4.5) * cos(uv.x * 3.0 + t * 2.1) * (0.65 + 0.65 * uAudioLow);
  float bgWave = exp(-abs(uv.y - waveY) * 32.0) * 0.42;

  // Heat gradient color (Cyan base -> Royal Violet mid -> White-Gold peak)
  vec3 barCol = mix(uColorLow.rgb, uColorMid.rgb, smoothstep(0.15, 0.72, brickHeight));
  barCol = mix(barCol, uColorPeak.rgb, smoothstep(0.68, 0.96, brickHeight));

  vec3 col = vec3(0.0);
  // Active LED bricks + soft bloom
  col += barCol * (brickMask * (isLit * 1.18 + dimTrack) + brickGlow * isLit);
  // Floating peak-hold caps
  col += mix(uColorPeak.rgb, vec3(1.0), 0.55) * (peakCap * 1.45 + peakHalo) * (0.85 + 0.55 * uAudioHigh);
  // Center horizon beam & harmonic wave
  col += mix(uColorLow.rgb, vec3(1.0), 0.48) * (horizonCore * (1.15 + 0.65 * uAudioLow) + horizonHalo);
  col += mix(uColorMid.rgb, uColorLow.rgb, 0.5 + 0.5 * sin(uv.x * 4.0 - t * 2.0)) * bgWave;

  col *= uGlow * (0.94 + 0.34 * uAudioLow);

  vec3 finalCol = 1.0 - exp(-col * 1.28);
  float peak = max(finalCol.r, max(finalCol.g, finalCol.b));
  float alpha = smoothstep(0.03, 0.38, peak);
  gl_FragColor = vec4(finalCol, alpha);
}
