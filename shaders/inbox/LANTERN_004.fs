/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "LANTERN_004: Cyber-Chochin Neon Corridor with twin perspective avenues of glowing cyan and magenta geometric lantern pillars flanking a reflective dark lacquer runway toward a bright festival horizon, resolution-independent AA, micro-dither, and separated Bass/High audio response.",
  "ISFVSN": "2.0",
  "CATEGORIES": ["LANTERN", "JAPANESE", "CYBER", "LAYER3"],
  "INPUTS": [
    { "NAME": "uSpeed", "LABEL": "Run Speed", "TYPE": "float", "DEFAULT": 1.15, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "uLanterns", "LABEL": "Lantern Depth", "TYPE": "float", "DEFAULT": 6.0, "MIN": 4.0, "MAX": 8.0 },
    { "NAME": "uGlowGain", "LABEL": "Neon Glow", "TYPE": "float", "DEFAULT": 1.32, "MIN": 0.3, "MAX": 2.5 },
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

  vec2 p = uv * (1.0 - uAudioBass * 0.10);
  vec3 cyan = vec3(0.14, 1.54, 1.66);
  vec3 magenta = vec3(1.62, 0.16, 0.96);
  vec3 whiteHot = vec3(1.60, 1.56, 1.66);
  float hiBoost = 1.0 + uAudioHigh * 0.88;

  vec3 col = vec3(0.008, 0.006, 0.022);
  col += mix(magenta, cyan, exp(-length(p) * 6.0)) * exp(-length(p) * 4.5) * (0.95 + uAudioBass * 0.45);

  // Twin perspective avenues of geometric glowing chochin lantern cylinders
  float nL = floor(uLanterns + 0.5);
  for (int i = 0; i < 8; i++) {
    if (float(i) >= nL) break;
    float fi = float(i);
    float gz = fract(t * 0.45 + fi / max(nL, 1.0));
    float s = mix(0.10, 1.15, gz * gz);
    float xPos = s * 0.62;
    float yPos = s * 0.14;
    vec2 lp = vec2(abs(p.x) - xPos, p.y - yPos);
    vec2 rp = vec2(abs(p.x) - xPos, p.y + yPos + 0.08 * s);
    vec2 sz = vec2(0.048, 0.105) * s * (1.0 + uAudioBass * 0.06);
    float dLan = sdBox(lp, sz) - 0.012 * s;
    float dRef = sdBox(rp, sz * vec2(1.0, 0.72)) - 0.012 * s;
    float rib = 0.75 + 0.25 * sin(lp.y / max(sz.y, 0.01) * 18.0);
    float fade = smoothstep(0.0, 0.16, gz) * (1.0 - smoothstep(0.84, 1.0, gz));
    vec3 lc = mod(fi, 2.0) < 0.5 ? magenta : cyan;
    float mLan = 1.0 - smoothstep(0.0, px * 2.0, dLan);
    col += lc * exp(-max(dLan, 0.0) * 28.0) * 0.65 * fade * hiBoost;
    col = mix(col, mix(lc, whiteHot, 0.35) * rib * hiBoost, mLan * fade);
    // Floor reflection
    col += lc * exp(-max(dRef, 0.0) * 18.0) * 0.28 * fade * smoothstep(0.0, -0.1, p.y);
  }
  col *= uGlowGain;

  col = 1.0 - exp(-col * 1.28);
  float dither = (hash21(gl_FragCoord.xy + fract(TIME)) - 0.5) * (1.0 / 255.0);
  col = clamp(col + dither, 0.0, 1.0);

  gl_FragColor = vec4(col, 1.0);
}
