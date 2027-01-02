/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "HYPERTUNNEL_002: Event Horizon Blackhole Vortex Tunnel with swirling molten amber/crimson accretion disc bands, dark central shadow disc, Einstein gravitational lensing ring glow, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["HYPERTUNNEL", "TUNNEL", "SPACE", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Swirl Speed", "TYPE": "float", "DEFAULT": 1.05, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uLensAmt", "LABEL": "Lens Twist", "TYPE": "float", "DEFAULT": 0.90, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uGlowGain", "LABEL": "Disc Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  vec3 col = vec3(0.012, 0.004, 0.003);
  vec3 moltenAmber = vec3(1.58, 0.72, 0.14);
  vec3 crimsonEdge = vec3(1.42, 0.14, 0.12);
  vec3 photonWhite = vec3(1.62, 1.42, 1.08);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  // Gravitational-lens logarithmic vortex bands
  float swirlA = a + (1.15 * uLensAmt) / max(r, 0.08) - t * 1.4;
  float band1 = 0.5 + 0.5 * sin(swirlA * 3.0 + r * 6.0);
  float band2 = 0.5 + 0.5 * sin(swirlA * 5.0 - r * 9.0 + t * 1.2);
  float filament = pow(band1 * 0.65 + band2 * 0.35, 2.2);
  float discFade = smoothstep(0.14, 0.24, r) * exp(-r * 2.15);
  col += mix(crimsonEdge, moltenAmber, filament) * filament * discFade * 1.85 * hiBoost;

  // Secondary warped polar sparks
  float noiseSpark = sin(swirlA * 12.0) * sin(r * 28.0 - t * 3.5);
  col += photonWhite * smoothstep(0.75, 0.98, noiseSpark) * discFade * 0.45 * hiBoost;

  // Razor Einstein photon ring around event horizon
  float ehR = 0.17 + uAudioBass * 0.025;
  float dRing = abs(r - ehR) - 0.004;
  col += photonWhite * ((1.0 - smoothstep(0.0, px * 1.8, dRing)) * 1.3 + exp(-max(dRing, 0.0) * 24.0) * 0.85) * hiBoost;

  // Jet-black central event horizon shadow
  col *= smoothstep(ehR - 0.025, ehR - 0.004, r);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
