/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HYPERTUNNEL_001: Relativistic Stardust Warp Speed Tunnel with 96-channel star-streak cylinder, blue-shift core to magenta-red Doppler edge shift, bright warp horizon flash, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HYPERTUNNEL", "TUNNEL", "SPACE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Warp Speed", "TYPE": "float", "DEFAULT": 1.35, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uStreakAmt", "LABEL": "Star Density", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "Warp Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  vec3 col = vec3(0.004, 0.005, 0.016);
  vec3 blueShift = vec3(0.35, 0.95, 1.65);
  vec3 redShift = vec3(1.56, 0.22, 0.62);
  vec3 pureWhite = vec3(1.58, 1.60, 1.68);
  float hiBoost = 1.0 + uAudioHigh * 0.80;

  // 2 parallax layers of 96-channel relativistic star streaks
  for (int l = 0; l < 2; l++) {
    float lf = float(l);
    float segN = 96.0 - lf * 32.0;
    float aF = (a + PI) / (2.0 * PI) * segN + lf * 0.37;
    float idx = floor(aF);
    float rnd = hash21(vec2(idx, 11.7 + lf * 23.1));

    float lineW = smoothstep(max(0.08 + 0.06 * r, px * 24.0), 0.0, abs(fract(aF) - 0.5));
    float spd = (1.6 + rnd * 2.4 + lf * 0.8 + uAudioBass * 1.1);
    float z = fract(0.65 / r - t * spd + rnd);
    float tail = pow(z, 3.8) * smoothstep(1.0, 0.85, z);
    float show = step(0.35 / max(uStreakAmt, 0.3), rnd);

    // Doppler color shift: blue near center, magenta-red near edges
    vec3 doppler = mix(blueShift, redShift, smoothstep(0.14, 0.72, r));
    vec3 sCol = mix(doppler, pureWhite, smoothstep(0.76, 0.96, z));
    col += sCol * lineW * tail * show * smoothstep(0.04, 0.24, r) * (0.95 - lf * 0.25) * hiBoost;
  }

  // Relativistic warp horizon core flash
  col += mix(pureWhite, blueShift, smoothstep(0.0, 0.25, r)) * exp(-r * 6.5) * (0.85 + uAudioBass * 0.48);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
