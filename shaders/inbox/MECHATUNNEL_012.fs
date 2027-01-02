/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_012: Laser-Cage Server Corridor with brutalist square steel hallway lined with scrolling cyan ceiling telemetry strips and crisp crisscrossing ruby-red security laser grids sliding toward camera, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Run Speed", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uLaserDens", "LABEL": "Laser Density", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "uGlowGain", "LABEL": "Laser Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.12);
  float dBox = max(abs(p.x) * 0.72, abs(p.y));
  float z = 0.6 / max(dBox, 0.015);
  float zS = z + t * (3.2 + uAudioBass * 1.4);

  vec3 ruby = vec3(1.66, 0.12, 0.22);
  vec3 cyan = vec3(0.14, 1.50, 1.66);
  vec3 darkWall = vec3(0.012, 0.016, 0.026);
  float hiBoost = 1.0 + uAudioHigh * 0.90;
  float depthFade = exp(-z * 0.11);

  // Brutalist square corridor wall edges & ceiling telemetry strips
  float isCorner = exp(-abs(abs(p.x) * 0.72 - abs(p.y)) * 42.0);
  float ceiling = smoothstep(0.05, 0.18, p.y) * smoothstep(0.28, 0.05, abs(p.x));
  float ceilBars = smoothstep(0.42, 0.85, sin(zS * 5.2)) * ceiling;
  vec3 col = darkWall + cyan * (ceilBars * 1.15 + isCorner * 0.45) * depthFade * hiBoost;

  // Crisp ruby-red security laser cage frames
  float nL = floor(uLaserDens + 0.5);
  for (int i = 0; i < 6; i++) {
    if (float(i) >= nL) break;
    float fi = float(i);
    float gz = fract(t * 0.48 + fi / max(nL, 1.0));
    float s = mix(0.06, 0.98, gz * gz);
    float inSquare = step(abs(p.x) * 0.72, s) * step(abs(p.y), s);
    float dFrame = abs(dBox - s) - 0.004 * gz;
    float offset = 0.35 * sin(t * 1.8 + fi * 2.1) * s;
    float dLaserH = abs(p.y - offset) - 0.0025;
    float dLaserV = abs(p.x - offset * 0.7) - 0.0025;
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.84, 1.0, gz));
    float frameL = (1.0 - smoothstep(0.0, px * 2.0, dFrame)) + exp(-max(dFrame, 0.0) * 34.0) * 0.42;
    float beams = ((1.0 - smoothstep(0.0, px * 1.8, dLaserH)) + (1.0 - smoothstep(0.0, px * 1.8, dLaserV))) * inSquare;
    col += cyan * frameL * fade * 0.65 * hiBoost;
    col += ruby * beams * fade * 1.25 * hiBoost;
  }

  col += vec3(1.58, 1.50, 1.58) * exp(-dBox * 20.0) * (0.85 + uAudioBass * 0.45);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
