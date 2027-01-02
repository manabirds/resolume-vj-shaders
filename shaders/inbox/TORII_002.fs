/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "TORII_002: Senbon Torii Vermilion Tunnel with iconic receding Fushimi-style vermilion lacquer torii gates plunging toward a warm golden sanctuary sunrise, reflective dark stone path beneath, glowing amber side aura, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORII", "JAPANESE", "NEWYEAR", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Walk Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGateCount", "LABEL": "Gate Count", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Shrine Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

float sdTorii(vec2 p, float s) {
  vec2 q = p / max(s, 0.01);
  // Twin vertical pillars
  float dPil = sdBox(vec2(abs(q.x) - 0.28, q.y + 0.06), vec2(0.036, 0.42));
  // Lower tie beam (nuki)
  float dNuki = sdBox(vec2(q.x, q.y - 0.20), vec2(0.42, 0.026));
  // Upper sweeping top beam (kasagi)
  float curve = 0.06 * q.x * q.x;
  float dKasagi = sdBox(vec2(q.x, q.y - 0.34 - curve), vec2(0.50, 0.038));
  // Central plaque (gakuzuka)
  float dPlaque = sdBox(vec2(q.x, q.y - 0.27), vec2(0.032, 0.06));
  return min(min(dPil, dNuki), min(dKasagi, dPlaque)) * s;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float px = 1.5 / RENDERSIZE.y;
  float t = TIME * uSpeed;

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  vec3 vermilion = vec3(1.62, 0.16, 0.10);
  vec3 gold = vec3(1.62, 1.24, 0.32);
  vec3 darkCap = vec3(0.04, 0.02, 0.025);
  float hiBoost = 1.0 + uAudioHigh * 0.85;

  // Sanctuary horizon glow
  vec3 col = vec3(0.016, 0.006, 0.008) + mix(vermilion, gold, exp(-length(p) * 5.0)) * exp(-length(p) * 3.8) * (1.15 + uAudioBass * 0.45);
  // Subtle perspective reflective path
  float pathMask = smoothstep(-0.04, -0.42, p.y) * smoothstep(0.45, 0.05, abs(p.x));
  col += gold * pathMask * 0.22 * (0.6 + 0.4 * sin(1.0 / max(-p.y, 0.05) + t * 2.5));

  // Receding Senbon Torii gates (far to near painter order)
  float nG = floor(uGateCount + 0.5);
  for (int i = 0; i < 8; i++) {
    if (float(i) >= nG) break;
    float fi = float(i);
    float gz = fract(t * 0.35 + fi / max(nG, 1.0));
    float s = mix(0.14, 1.65, gz * gz) * (1.0 + uAudioBass * 0.05);
    float dG = sdTorii(p + vec2(0.0, 0.04 * gz), s);
    float mG = 1.0 - smoothstep(0.0, px * 2.2, dG);
    float rim = exp(-max(dG, 0.0) * 32.0);
    float fade = smoothstep(0.0, 0.14, gz) * (1.0 - smoothstep(0.86, 1.0, gz));
    vec3 gateCol = mix(darkCap, vermilion, 0.35 + 0.65 * fade);
    col = mix(col, gateCol + gold * exp(-abs(dG) * 65.0) * 0.42 * hiBoost, mG * fade * 0.94);
    col += vermilion * rim * fade * 0.25 * hiBoost;
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
