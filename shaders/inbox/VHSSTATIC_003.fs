/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "VHSSTATIC_003: Emergency Broadcast Signal Disruption with menacing crimson/amber/white diagonal warning bars shredded by horizontal RF interference waves, rolling dark shutter bars, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["VHSSTATIC", "GLITCH", "ANALOG", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Signal Speed", "TYPE": "float", "DEFAULT": 1.22, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uRfNoise", "LABEL": "RF Shred", "TYPE": "float", "DEFAULT": 0.88, "MIN": 0.1, "MAX": 1.6 },
    { "NAME": "uGlowGain", "LABEL": "Alert Gain", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  // Horizontal RF shredding offset
  float rf = (hash21(vec2(floor(gl_FragCoord.y * 0.4), floor(t * 22.0))) - 0.5) * 0.16 * uRfNoise * (0.4 + uAudioHigh);
  vec2 p = vec2(uv.x + rf, uv.y) * (1.0 - uAudioBass * 0.12);

  // Diagonal emergency bars
  float diag = fract((p.x + p.y * 0.75) * 4.5 - t * 1.6);
  vec3 col = vec3(0.018, 0.005, 0.005);
  vec3 alertRed = vec3(1.58, 0.12, 0.12);
  vec3 alertAmber = vec3(1.58, 0.78, 0.10);
  vec3 starkWhite = vec3(1.52, 1.48, 1.46);

  float barMask = smoothstep(0.05, 0.0, abs(abs(p.y) - 0.34) - 0.08);
  vec3 stripeCol = diag < 0.35 ? alertRed : (diag < 0.65 ? alertAmber : vec3(0.02));
  col += stripeCol * barMask * 1.15;

  // Center alert diamond reticle pulsing harshly
  float dDia = abs(abs(p.x) + abs(p.y) - (0.20 + 0.04 * sin(t * 8.0) + uAudioBass * 0.05)) - 0.012;
  col += starkWhite * (1.0 - smoothstep(0.0, px * 2.2, dDia)) * (0.85 + uAudioHigh * 0.8);

  // Rolling dark CRT shutter band + crackling RF scan lines
  float shutter = 0.25 + 0.75 * smoothstep(-0.2, 0.4, sin(uv.y * 9.0 + t * 4.5));
  float crack = step(0.94 - uAudioHigh * 0.08, hash21(vec2(floor(gl_FragCoord.y * 0.5), floor(t * 28.0))));
  col = col * shutter + starkWhite * crack * 0.85;
  col *= 0.86 + 0.14 * sin(gl_FragCoord.y * 2.1);
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
