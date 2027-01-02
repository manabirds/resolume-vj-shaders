/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "ASANOHA_003: Asanoha v4 Indigo Frost winter hemp-leaf lattice with deep aizome indigo tiles, razor silver-white star geometry, radial pulse wave, and crystalline diamond glints, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ASANOHA", "JAPANESE", "WINTER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Pulse Speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uScale", "LABEL": "Tile Scale", "TYPE": "float", "DEFAULT": 4.8, "MIN": 2.4, "MAX": 8.5 },
    { "NAME": "uGlowGain", "LABEL": "Frost Glow", "TYPE": "float", "DEFAULT": 1.30, "MIN": 0.3, "MAX": 2.5 },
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

  float sc = uScale - uAudioBass * 0.38;
  vec2 p = uv * sc;
  vec2 id = floor(p);
  vec2 gv = fract(p) - 0.5;
  vec2 ag = abs(gv);

  float dEdge = min(0.5 - ag.x, 0.5 - ag.y);
  float dDiag = min(abs(ag.x - ag.y), abs(ag.x + ag.y - 0.5)) * 0.7071;
  float dCross = min(ag.x, ag.y);
  float dLine = min(dEdge, min(dDiag, dCross));

  float radPulse = 0.5 + 0.5 * sin(length(uv) * 12.0 - t * 3.2);
  float rnd = hash21(id);
  float glint = step(0.80, rnd) * (0.5 + 0.5 * sin(t * 5.5 + rnd * 22.0));

  vec3 indigo = vec3(0.024, 0.058, 0.168);
  vec3 iceCyan = vec3(0.32, 1.38, 1.66);
  vec3 silver = vec3(1.52, 1.58, 1.66);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  float lw = max(px * sc * 2.1, 0.016);
  float lineM = 1.0 - smoothstep(0.0, lw, dLine - 0.008);
  vec3 col = indigo * (0.85 + 0.45 * radPulse);
  col += mix(iceCyan, silver, radPulse * 0.65) * (lineM * 1.15 + exp(-dLine * 28.0) * 0.42) * hiBoost;
  col += silver * (1.0 - smoothstep(0.02, 0.07, length(gv))) * glint * 1.25 * hiBoost;
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
