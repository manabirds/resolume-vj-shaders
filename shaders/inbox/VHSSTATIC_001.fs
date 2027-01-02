/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "VHSSTATIC_001: Dead Channel Analog TV Tracking Noise with high-frequency snow static, thick rolling horizontal tracking-error distortion bands, phosphor RGB scanline separation, sudden vertical hold roll, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["VHSSTATIC", "GLITCH", "ANALOG", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tape Speed", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uTrackErr", "LABEL": "Tracking Error", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "CRT Gain", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Vertical hold roll & rolling tracking-error distortion bar
  float yRolled = fract(uv.y + 0.5 + t * (0.14 + uAudioBass * 0.22)) - 0.5;
  float bandY = sin(yRolled * 7.0 - t * 2.1);
  float trackBand = smoothstep(0.65, 0.96, bandY) * uTrackErr;
  float lineJitter = (hash21(vec2(floor(gl_FragCoord.y * 0.5), floor(t * 24.0))) - 0.5) * 0.24 * (trackBand + uAudioHigh * 0.4);

  vec2 p = vec2(uv.x + lineJitter, yRolled);

  // Analog snow noise quantized slightly for crisp CRT grain
  float grainR = hash21(floor(vec2(p.x + 0.014, p.y) * vec2(220.0, 140.0)) + floor(t * 30.0) * 1.37);
  float grainG = hash21(floor(vec2(p.x, p.y) * vec2(220.0, 140.0)) + floor(t * 30.0) * 1.37);
  float grainB = hash21(floor(vec2(p.x - 0.014, p.y) * vec2(220.0, 140.0)) + floor(t * 30.0) * 1.37);

  // Ghosted sync frame bars behind snow
  float syncBar = smoothstep(0.06, 0.0, abs(abs(p.y) - 0.44));
  float vhsStreak = smoothstep(0.86, 0.99, hash21(vec2(floor(gl_FragCoord.y * 0.35), floor(t * 18.0)))) * trackBand;

  float hiBoost = 1.0 + uAudioHigh * 0.80;
  vec3 snow = vec3(grainR, grainG, grainB) * (0.38 + 0.82 * trackBand);
  vec3 col = snow * vec3(0.95, 1.08, 1.02) + vec3(1.52, 1.48, 1.56) * vhsStreak * 1.15;
  col += vec3(0.15, 0.85, 0.55) * syncBar * 0.55;

  // Heavy CRT scanlines & vignette
  float scan = 0.72 + 0.28 * sin(gl_FragCoord.y * 2.2 + px * 0.0);
  float vig = smoothstep(1.15, 0.25, length(uv));
  col *= scan * vig * hiBoost * uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
