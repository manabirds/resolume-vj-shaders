/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MECHATUNNEL_007: Hex Conduit Cryo-Vault tunnel with beveled 6-sided steel bulkhead frames plunging forward, icy cyan cryogenic pipe seams, flickering strobe rivet bolts, deep steel-blue vignette, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MECHATUNNEL", "MECHA", "TUNNEL", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Tunnel Speed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uRingDensity", "LABEL": "Bulkhead Rate", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "uGlowGain", "LABEL": "Cryo Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float hexDist(vec2 p) {
  p = abs(p);
  return max(dot(p, normalize(vec2(1.0, 1.7320508))), p.x);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * rot2(sin(t * 0.32) * 0.14) * (1.0 - uAudioBass * 0.10);
  float hd = max(hexDist(p), 0.008);
  float z = 0.9 / hd;
  float zS = z + t * (2.6 + uAudioBass * 1.4);

  vec3 cryoCyan = vec3(0.14, 1.42, 1.66);
  vec3 iceWhite = vec3(1.48, 1.62, 1.66);
  vec3 steelDark = vec3(0.025, 0.048, 0.088);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Hex tunnel wall panels and glowing cryogenic seams
  float depthFade = exp(-z * 0.14);
  float ringF = fract(zS * 0.55);
  float dSeam = abs(ringF - 0.5) - 0.045;
  float seamGlow = (1.0 - smoothstep(0.0, 0.05, dSeam)) * depthFade;

  // 6 corner conduits & pulsing rivet dots
  float a = atan(p.y, p.x);
  float seg = PI / 3.0;
  float cornerA = abs(mod(a + seg * 0.5, seg) - seg * 0.5);
  float dPipe = cornerA * hd;
  float pipeLine = (1.0 - smoothstep(0.0, px * 2.5, dPipe - 0.008)) * depthFade;
  float pipeGlow = exp(-dPipe * 36.0) * depthFade;

  vec3 col = vec3(0.007, 0.014, 0.030);
  col += steelDark * (0.65 + 0.35 * cos(zS * 3.14159)) * depthFade;
  col += cryoCyan * (seamGlow * 0.85 + pipeGlow * 0.72 + pipeLine * 0.95) * hiBoost;

  // Layered flying beveled hex bulkhead gates
  float nG = floor(uRingDensity + 0.5);
  for (int i = 0; i < 6; i++) {
    if (float(i) >= nG) break;
    float fi = float(i);
    float gz = fract(t * 0.42 + fi / max(nG, 1.0));
    float rad = mix(0.06, 0.96, gz * gz) * (1.0 + uAudioBass * 0.06);
    float dHex = abs(hexDist(p * rot2(fi * 0.02)) - rad) - mix(0.003, 0.014, gz);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.80, 1.0, gz));
    vec3 gc = mix(cryoCyan, iceWhite, smoothstep(0.55, 0.95, gz));
    col += gc * ((1.0 - smoothstep(0.0, px * 2.0, dHex)) * 1.15 + exp(-max(dHex, 0.0) * 32.0) * 0.55) * fade * hiBoost;
  }

  // Deep cold aperture center
  col += cryoCyan * exp(-hd * 16.0) * (0.55 + uAudioBass * 0.35);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
