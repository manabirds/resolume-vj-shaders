/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "EYEHORROR_002: Abyssal Tentacle Maw with swirling 8-arm eldritch shadow tentacles spiraling into a jagged toothed void mouth, sickly-green and blood-red rim light, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["EYEHORROR", "HORROR", "ORGANIC", "LAYER4"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Writhe Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uArms", "LABEL": "Tentacle Count", "TYPE": "float", "DEFAULT": 8.0, "MIN": 5.0, "MAX": 14.0 },
    { "NAME": "uGlowGain", "LABEL": "Abyss Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  // Swirling eldritch tentacle vortex
  float nA = floor(uArms + 0.5);
  float twist = 1.4 / max(r, 0.12) * 0.28 + sin(r * 10.0 - t * 2.2) * 0.28;
  float wave = sin((a + twist - t * 0.55) * nA);
  float rim = pow(max(1.0 - abs(wave), 0.0), 6.0);
  float body = smoothstep(-0.15, 0.25, wave);

  vec3 sickGreen = vec3(0.24, 1.38, 0.56);
  vec3 bloodRed = vec3(1.56, 0.12, 0.16);
  vec3 col = mix(vec3(0.012, 0.008, 0.014), vec3(0.05, 0.08, 0.06), body);
  float hiBoost = 1.0 + uAudioHigh * 0.82;
  col += mix(sickGreen, bloodRed, smoothstep(0.55, 0.15, r)) * rim * 1.15 * smoothstep(0.14, 0.35, r) * hiBoost;

  // Jagged toothed abyssal void maw at center
  float mawR = 0.18 + uAudioBass * 0.04;
  float teeth = 0.055 * pow(abs(sin(a * 9.0 + t * 0.4)), 0.6);
  float dMaw = abs(r - (mawR + teeth * 0.5)) - 0.005;
  col += bloodRed * ((1.0 - smoothstep(0.0, px * 2.0, dMaw)) + exp(-max(dMaw, 0.0) * 24.0) * 0.65) * hiBoost;
  // White bone teeth tips
  float toothMask = smoothstep(mawR + 0.01, mawR, r) * smoothstep(mawR - teeth, mawR - teeth + 0.015, r);
  col += vec3(1.42, 1.32, 1.12) * toothMask * 0.85;
  // Bottomless throat shadow
  col *= smoothstep(mawR - 0.06, mawR - 0.01, r);

  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
