/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "BLACKHOLE_001: Gargantua Accretion Ring with gravitationally bent golden-white plasma disk arching over and under a pitch-black event horizon, asymmetric Doppler relativistic beaming, swirling plasma filaments, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["BLACKHOLE", "SPACE", "COSMIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Orbit Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uTilt", "LABEL": "Disk Tilt", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.08, "MAX": 0.48 },
    { "NAME": "uGlowGain", "LABEL": "Plasma Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.14);
  float r = max(length(p), 0.0005);
  float ang = atan(p.y, p.x);

  float rH = 0.18 + uAudioBass * 0.025;
  // Gravitationally lensed halo arching above & below horizon
  float lensed = exp(-abs(r - rH * 1.18) * 28.0) * (0.95 + 0.35 * sin(ang * 4.0 - t * 2.2));
  float photonRing = 1.0 - smoothstep(0.0, px * 2.2, abs(r - rH * 1.04) - 0.003);

  // Horizontal foreground/background tilted accretion disk
  vec2 dp = vec2(p.x, p.y / max(uTilt, 0.08));
  float dr = max(length(dp), 0.0005);
  float da = atan(dp.y, dp.x);
  float swirl = 0.5 + 0.5 * sin(dr * 36.0 - t * 4.8 + da * 3.0);
  float swirl2 = 0.5 + 0.5 * cos(dr * 62.0 + t * 6.5 - da * 5.0);
  float diskMask = smoothstep(rH * 0.9, rH * 1.5, dr) * smoothstep(0.88, 0.28, dr);
  float doppler = 0.55 + 0.75 * smoothstep(-0.5, 0.5, -p.x / max(r, 0.08));

  vec3 amber = vec3(1.62, 0.78, 0.18);
  vec3 crimson = vec3(1.48, 0.20, 0.12);
  vec3 whiteHot = vec3(1.62, 1.52, 1.32);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  // Crisp pinpoint starfield warped slightly around singularity
  vec2 sp = p * (1.0 + 0.04 / max(r * r, 0.02)) * 22.0;
  vec2 sc = floor(sp);
  vec2 sf = fract(sp) - 0.5;
  float sh = hash21(sc);
  vec2 sj = (vec2(sh, fract(sh * 19.7)) - 0.5) * 0.65;
  float starDot = smoothstep(0.14, 0.02, length(sf - sj));
  float star = starDot * smoothstep(0.90, 0.99, sh) * smoothstep(rH * 1.15, rH * 2.1, r);

  vec3 col = vec3(0.004, 0.003, 0.009) + vec3(0.85, 0.92, 1.2) * star * hiBoost;
  vec3 diskCol = mix(crimson, amber, swirl) * (0.65 + 0.65 * swirl2) * doppler;
  col += diskCol * diskMask * 1.25 * hiBoost;
  col += mix(amber, whiteHot, 0.55) * (lensed * 1.05 + photonRing * 1.35) * doppler * hiBoost;

  // Pitch-black event horizon cutout (front side leaves foreground disk visible)
  float horizon = 1.0 - smoothstep(rH - px * 2.0, rH + px * 2.0, r);
  float frontDisk = smoothstep(-0.02, 0.025, -p.y) * smoothstep(0.08, 0.01, abs(p.y + 0.02));
  col = mix(col, vec3(0.001, 0.001, 0.002), horizon * (1.0 - frontDisk * diskMask * 0.9));
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
