/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "TORII_004: Moonlit Gold-Leaf Torii Halo with a serene deep-indigo night sky, blazing cream-gold full moon framing a stark black-and-gold sacred torii gate, gently drifting luminous embers and crescent clouds, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORII", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Drift Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uMoonSize", "LABEL": "Moon Size", "TYPE": "float", "DEFAULT": 0.30, "MIN": 0.18, "MAX": 0.42 },
    { "NAME": "uGlowGain", "LABEL": "Moon Glow", "TYPE": "float", "DEFAULT": 1.28, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uAudioBass", "LABEL": "Audio Bass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "LABEL": "Audio High", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
  p = fract(p * vec2(127.1, 311.7));
  p += dot(p, p + 34.53);
  return fract(p.x * p.y);
}

float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.08);
  vec3 gold = vec3(1.62, 1.28, 0.36);
  vec3 moonCol = vec3(1.60, 1.50, 1.22);
  vec3 night = vec3(0.012, 0.018, 0.048);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Blazing full moon + atmospheric gold halo
  float mRad = uMoonSize + uAudioBass * 0.025;
  float rM = length(p - vec2(0.0, 0.04));
  float moonMask = 1.0 - smoothstep(mRad - px * 2.0, mRad + px * 2.0, rM);
  vec3 col = night + gold * exp(-abs(rM - mRad) * 9.0) * 0.55;
  col = mix(col, moonCol * (0.94 + 0.06 * sin(p.y * 18.0 + p.x * 12.0)), moonMask);

  // Crisp gold mist ribbon drifting across moon
  float mistY = 0.04 + 0.04 * sin(p.x * 4.5 + t * 0.9);
  float mist = smoothstep(0.045, 0.0, abs(p.y - mistY)) * smoothstep(0.85, 0.25, abs(p.x));
  col = mix(col, gold * 0.78, mist * 0.35);

  // Stark silhouette Torii with crisp gold rim edge
  float dPil = sdBox(vec2(abs(p.x) - 0.22, p.y + 0.08), vec2(0.032, 0.30));
  float dNuki = sdBox(vec2(p.x, p.y - 0.10), vec2(0.35, 0.022));
  float curve = 0.07 * p.x * p.x;
  float dKas = sdBox(vec2(p.x, p.y - 0.21 - curve), vec2(0.42, 0.032));
  float dPlq = sdBox(vec2(p.x, p.y - 0.155), vec2(0.026, 0.048));
  float dTorii = min(min(dPil, dNuki), min(dKas, dPlq));
  float mT = 1.0 - smoothstep(0.0, px * 2.0, dTorii);
  float rimT = 1.0 - smoothstep(0.0, px * 2.0, abs(dTorii) - 0.004);
  col = mix(col, vec3(0.015, 0.012, 0.018), mT);
  col += gold * rimT * 1.15 * hiBoost;

  // Drifting golden embers/petals
  vec2 ep = uv * 12.0 + vec2(sin(t * 0.7) * 0.4, -t * 0.6);
  float eh = hash21(floor(ep));
  col += gold * smoothstep(0.12, 0.02, length(fract(ep) - 0.5)) * step(0.86, eh) * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
