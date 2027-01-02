/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "MADCHAOS_003: Psychotic Checker Explode with melting polar checkerboard and concentric strobe rings tearing apart under high-frequency horizontal/vertical jitter tears and harsh crimson/white/black inversions, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["MADCHAOS", "GLITCH", "CHAOS", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Chaos Speed", "TYPE": "float", "DEFAULT": 1.38, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "uTearAmt", "LABEL": "Tear Jitter", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Strobe Gain", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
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
  float qt = floor(t * 12.0);

  // Dual-axis jitter tear
  float jx = step(0.74, hash21(vec2(floor(uv.y * 18.0), qt))) * (hash21(vec2(qt, floor(uv.y * 18.0))) - 0.5) * 0.28 * uTearAmt;
  float jy = step(0.80, hash21(vec2(floor(uv.x * 16.0), qt + 7.1))) * (hash21(vec2(qt + 7.1, floor(uv.x * 16.0))) - 0.5) * 0.22 * uTearAmt;
  vec2 p = (uv + vec2(jx, jy)) * (1.0 - uAudioBass * 0.20);

  float r = max(length(p), 0.005);
  float a = atan(p.y, p.x);

  float checker = mod(floor(log(r) * 7.0 - t * 4.2) + floor((a + PI) / (2.0 * PI) * 16.0 + sin(r * 14.0 - t * 5.0) * 1.4), 2.0);
  float ring = 1.0 - smoothstep(0.0, px * 3.0, abs(sin(r * 24.0 - t * 7.0)) - 0.14);

  vec3 col = mix(vec3(0.015, 0.005, 0.008), vec3(1.52), checker);
  col = mix(col, vec3(1.62, 0.08, 0.16), ring * 0.85);

  // Harsh alternating strobe inversion
  float inv = step(0.76, fract(qt * 0.382)) * (0.5 + 0.5 * uAudioHigh);
  col = mix(col, vec3(1.15) - col * 0.9, inv * 0.72);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
