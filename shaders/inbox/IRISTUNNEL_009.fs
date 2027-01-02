/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_009: Brutalist Steel-White Shutter Strobe with heavy monochrome 10-blade industrial iris slamming open and closed to beat pulses, blinding white edge slits, precision vernier compass degree ticks, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Strobe Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uBladeAmt", "LABEL": "Iris Contrast", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Flash Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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
  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  vec3 crispWhite = vec3(1.58, 1.62, 1.66);
  vec3 coolSteel = vec3(0.42, 0.48, 0.58);
  vec3 crimsonDot = vec3(1.64, 0.14, 0.18);
  float hiBoost = 1.0 + uAudioHigh * 0.90;

  vec3 col = vec3(0.012, 0.014, 0.018);

  // Heavy 10-blade industrial monochrome iris rings
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.46 + fi * 0.25);
    float slam = 0.08 * sin(t * 3.8 + fi) * uAudioBass;
    float rad = mix(0.11, 1.02, z * z) + slam;
    float seg = 2.0 * PI / 10.0;
    float ba = mod(a + t * 0.25 * (mod(fi, 2.0) < 0.5 ? 1.0 : -1.0) + PI, seg) - seg * 0.5;
    float bladeGap = smoothstep(0.008, 0.025, abs(ba));
    float dRing = abs(r - rad) - 0.005;
    float fade = smoothstep(0.0, 0.14, z) * (1.0 - smoothstep(0.82, 1.0, z));
    float slab = smoothstep(0.095 * z, 0.04 * z, abs(r - rad - 0.03 * z)) * bladeGap;
    col = mix(col, vec3(0.035, 0.04, 0.05) + coolSteel * 0.18 * (0.5 + 0.5 * ba), slab * fade * 0.85 * min(uBladeAmt, 1.2));
    col += crispWhite * ((1.0 - smoothstep(0.0, px * 1.8, dRing)) * 1.25 + exp(-max(dRing, 0.0) * 42.0) * 0.52) * fade * bladeGap * hiBoost;
  }

  // Fine vernier degree ticks around outer lens barrel
  float ticks = smoothstep(0.82, 0.96, abs(sin((a - t * 0.22) * 36.0)));
  col += crispWhite * (1.0 - smoothstep(0.0, px * 2.0, abs(r - 0.41) - 0.012)) * ticks * 0.65 * hiBoost;
  float majTicks = smoothstep(0.95, 0.995, abs(sin((a + t * 0.11) * 6.0)));
  col += crimsonDot * (1.0 - smoothstep(0.0, px * 2.2, abs(r - 0.445) - 0.010)) * majTicks * 1.05 * hiBoost;

  // Inner aperture ring
  col += crispWhite * (1.0 - smoothstep(0.0, px * 1.8, abs(r - 0.14) - 0.003)) * 0.95;
  col *= smoothstep(0.04, 0.09, r);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
