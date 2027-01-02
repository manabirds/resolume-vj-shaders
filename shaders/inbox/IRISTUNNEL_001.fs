/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "IRISTUNNEL_001: Optical Iris & Blue LED Turbine Tunnel with 42 radial purple-blue LED fin arrays, 12-blade dark metallic iris shutter plates with crisp white slits, warm-white double halo core rings, fine HUD dial ticks/arcs, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["IRISTUNNEL", "TUNNEL", "MECHA", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uIrisAmt", "LABEL": "Iris Contrast", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGlowGain", "LABEL": "LED Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

const float PI = 3.14159265359;

mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

// Multi-layer fake glow
vec3 multiGlow(float d, float px, vec3 color, float hiBoost) {
  float core = (1.0 - smoothstep(0.0, px * 1.6, d)) * hiBoost;
  float midGlow = exp(-max(d, 0.0) * 20.0);
  float wideGlow = exp(-max(d, 0.0) * 5.0);
  return color * (core * 1.2 + midGlow * 0.56 + wideGlow * 0.22);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Subtle camera roll & bass-driven zoom
  float zoom = 1.0 - uAudioBass * 0.08;
  vec2 p = uv * zoom;
  p *= rot2(sin(t * 0.32) * 0.06);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  // Deep obsidian-blue base
  vec3 col = vec3(0.008, 0.010, 0.026);
  float hiBoost = 1.0 + uAudioHigh * 0.78;

  vec3 ledBlue = vec3(0.22, 0.42, 1.55);
  vec3 ledViolet = vec3(0.45, 0.28, 1.48);
  vec3 warmWhite = vec3(1.55, 1.44, 1.22);
  vec3 crispWhite = vec3(1.48, 1.52, 1.62);

  // Outer radial blue-violet LED fin arrays across depth rings (42 fins)
  float finCount = 42.0;
  float aFin = (a + PI) / (2.0 * PI) * finCount;
  float finIdx = floor(aFin);
  float finF = abs(fract(aFin) - 0.5);
  float finRnd = hash21(vec2(finIdx, 11.7));
  float finBar = smoothstep(0.18, 0.04, finF);

  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float z = fract(t * 0.46 + fi * 0.25);
    float rad = mix(0.14, 1.28, z * z);
    float band = smoothstep(0.14 * z, 0.0, abs(r - rad));
    float pulse = 0.65 + 0.35 * sin(finIdx * 0.7 + t * 3.0 + fi * 1.9);
    float fade = smoothstep(0.0, 0.16, z) * (1.0 - smoothstep(0.78, 1.0, z));
    vec3 barCol = mix(ledBlue, ledViolet, 0.5 + 0.5 * sin(fi * 1.4 + finRnd * 3.1));
    col += barCol * finBar * band * fade * pulse * (0.72 + finRnd * 0.35) * hiBoost;
  }

  // Alternating dark metallic 12-blade iris shutter plates with crisp white slits
  float irisCycle = fract(t * 0.52);
  float irisRad = mix(0.18, 1.08, irisCycle * irisCycle) * (1.0 - uAudioBass * 0.04);
  float irisWidth = 0.08 * mix(0.4, 1.5, irisCycle);
  float inIris = smoothstep(irisWidth, irisWidth * 0.65, abs(r - irisRad));
  float bladeMask = step(0.12, fract((a + PI) / (2.0 * PI) * 12.0 + irisCycle * 0.5));
  float irisFade = smoothstep(0.04, 0.22, irisCycle) * (1.0 - smoothstep(0.78, 1.0, irisCycle));

  col = mix(col, vec3(0.012, 0.016, 0.032), inIris * bladeMask * irisFade * 0.85 * min(uIrisAmt, 1.1));

  // Crisp white edge slit on the iris shutter ring
  float dSlit = abs(abs(r - irisRad) - irisWidth * 0.82);
  col += multiGlow(dSlit, px * 1.8, crispWhite, hiBoost) * bladeMask * irisFade * 0.55 * uIrisAmt;

  // Warm-white double halo core rings around the center aperture
  float coreRad1 = 0.21 + uAudioBass * 0.025;
  float coreRad2 = 0.26 + uAudioBass * 0.032;
  float dCore1 = abs(r - coreRad1) - 0.004;
  float dCore2 = abs(r - coreRad2) - 0.0025;
  col += multiGlow(dCore1, px * 1.8, warmWhite, hiBoost) * 0.88;
  col += multiGlow(dCore2, px * 1.8, warmWhite, hiBoost) * 0.52;

  // Fine HUD dial ticks & segmented arcs inside core aperture
  float ra = a - t * 0.42;
  float ticks = smoothstep(0.76, 0.96, abs(sin(ra * 36.0)));
  float dTick = abs(r - 0.165) - 0.012;
  col += crispWhite * (1.0 - smoothstep(0.0, px * 2.0, dTick)) * ticks * 0.42 * hiBoost;

  float arcMask = step(0.15, sin(a * 3.0 + t * 0.85));
  float dArc = abs(r - 0.12) - 0.0025;
  col += ledBlue * (1.0 - smoothstep(0.0, px * 2.0, dArc)) * arcMask * 0.65 * hiBoost;

  // Deep black central lens cavity
  col *= smoothstep(0.04, 0.11, r);

  // Apply glow gain
  col *= uGlowGain;

  // Tonemap + anti-banding dither
  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
