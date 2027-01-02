/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "VHSSTATIC_002: Bad Sync Ghost Test Pattern with stark monochrome oscillating calibration bars warped by analog wow/flutter, triple-ghost RGB phosphor bleed, crackling interference spikes, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["VHSSTATIC", "GLITCH", "ANALOG", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Flutter Speed", "TYPE": "float", "DEFAULT": 1.18, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uFlutter", "LABEL": "Sync Warp", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.1, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Phosphor Gain", "TYPE": "float", "DEFAULT": 1.26, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float testBars(vec2 p, float t, float px) {
  float bars = step(0.45, fract(p.x * 5.0 + floor(t * 2.0) * 0.2));
  float ring = 1.0 - smoothstep(0.0, px * 2.2, abs(length(p) - 0.34) - 0.014);
  float crossH = 1.0 - smoothstep(0.0, px * 2.0, abs(p.y) - 0.008);
  return max(bars * step(abs(p.y), 0.32), max(ring, crossH));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  // Analog tape wow/flutter horizontal sinusoidal wobble + spikes
  float wobble = sin(uv.y * 14.0 - t * 6.5) * 0.032 * uFlutter
               + sin(uv.y * 42.0 + t * 19.0) * 0.012 * (uFlutter + uAudioHigh);
  float spike = step(0.95, hash21(vec2(floor(uv.y * 64.0), floor(t * 16.0)))) * (hash21(vec2(t, uv.y)) - 0.5) * 0.36;
  vec2 p = vec2(uv.x + wobble + spike, uv.y * (1.0 - uAudioBass * 0.14));

  // Triple-ghost RGB phosphor bleed
  float bleed = (0.022 + 0.032 * uAudioHigh) * uFlutter;
  float gR = testBars(p + vec2(bleed, 0.0), t, px);
  float gG = testBars(p, t, px);
  float gB = testBars(p - vec2(bleed, 0.0), t, px);

  vec3 col = vec3(gR * 1.15, gG * 1.12, gB * 1.22);
  col += vec3(hash21(uv * 240.0 + t)) * 0.14;
  col *= 0.80 + 0.20 * sin(gl_FragCoord.y * 2.0);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
