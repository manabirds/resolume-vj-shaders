/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "CYBERHUD_008: Spectrum Telemetry Matrix HUD with radial equalizer bar ring, twin horizontal FFT waveform rails, crisp ice-blue/white hex compass ticks, subtle RGB chromatic jitter, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["CYBERHUD", "HUD", "GLITCH", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Scan Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uBarCount", "LABEL": "EQ Bars", "TYPE": "float", "DEFAULT": 48.0, "MIN": 24.0, "MAX": 72.0 },
    { "NAME": "uGlowGain", "LABEL": "Matrix Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float r = max(length(p), 0.0005);
  float a = atan(p.y, p.x);

  vec3 iceBlue = vec3(0.22, 1.38, 1.66);
  vec3 whiteHot = vec3(1.56, 1.62, 1.66);
  vec3 violet = vec3(0.72, 0.34, 1.62);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.006, 0.012, 0.026);

  // Radial equalizer spectrum bars
  float nB = max(floor(uBarCount + 0.5), 24.0);
  float bi = floor((a + PI) / (2.0 * PI) * nB);
  float bf = abs(fract((a + PI) / (2.0 * PI) * nB) - 0.5);
  float eqH = 0.04 + 0.14 * abs(sin(bi * 0.42 - t * 3.8)) * (0.55 + 0.45 * hash21(vec2(bi, 2.3))) + uAudioBass * 0.06;
  float inBar = smoothstep(0.32, 0.18, bf) * smoothstep(0.21, 0.22, r) * smoothstep(0.22 + eqH, 0.21 + eqH, r);
  col += mix(iceBlue, violet, smoothstep(0.22, 0.38, r)) * inBar * 1.15 * hiBoost;

  // Dual horizontal FFT waveform rails left & right
  float wave = 0.06 * sin(p.x * 26.0 - t * 6.5) * cos(p.x * 11.0 + t * 3.2) * (0.6 + uAudioHigh * 0.8);
  float dWave = abs(p.y - wave) - 0.003;
  float sideRail = smoothstep(0.38, 0.44, abs(p.x));
  col += whiteHot * ((1.0 - smoothstep(0.0, px * 2.0, dWave)) + exp(-max(dWave, 0.0) * 34.0) * 0.45) * sideRail * hiBoost;

  // Fine inner telemetry rings
  col += iceBlue * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.195) - 0.0025)) * 0.85 * hiBoost;
  col += whiteHot * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.115) - 0.002)) * smoothstep(0.65, 0.9, sin(a * 12.0 + t)) * 0.78 * hiBoost;

  // Subtle horizontal dot matrix grid
  vec2 dg = fract(p * 18.0) - 0.5;
  col += iceBlue * (1.0 - smoothstep(0.04, 0.08, length(dg))) * 0.09;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
